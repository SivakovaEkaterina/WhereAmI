using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class Markers : MonoBehaviour
{
    [System.Serializable]
    public class PathPoint
    {
        public string name;
        public Vector3 position;
        public string pointType;
        public List<Edge> Edges { get; set; } = new List<Edge>();

        public PathPoint(string name, Vector3 position, string pointType)
        {
            this.name = name;
            this.position = position;
            this.pointType = pointType;
            Edges = new List<Edge>();
        }
    }

    public class Edge
    {
        public PathPoint TargetPoint { get; set; }
        public float Time { get; set; }
        public float Distance { get; set; }

        public Edge(PathPoint targetPoint, float time, float distance)
        {
            TargetPoint = targetPoint;
            Time = time;
            Distance = distance;
        }
    }

    [System.Serializable]
    public class SerializablePathPoint
    {
        public string name;
        public Vector3 position;
        public string pointType;
        public List<SerializableEdge> edges = new List<SerializableEdge>();
    }

    [System.Serializable]
    public class SerializableEdge
    {
        public string targetPointName;
        public float time;
        public float distance;
    }

    [System.Serializable]
    public class PointDisplayInfo
    {
        public string name;
        public GameObject linkedObject;
        public Vector3 position;
        public string pointType;
        public List<EdgeDisplayInfo> connections = new List<EdgeDisplayInfo>();
    }

    [System.Serializable]
    public class EdgeDisplayInfo
    {
        public GameObject targetObject;
        public float time;
        public float distance;
    }

    [System.Serializable]
    public class FloorData
    {
        public string floorName;
        public List<SerializablePathPoint> points = new List<SerializablePathPoint>();
    }

    [System.Serializable]
    public class TerritoryData
    {
        public string name;
        public string address;
        public List<FloorData> floors = new List<FloorData>();
    }

    public static List<PathPoint> pathPoints = new List<PathPoint>();
    private Dictionary<string, PathPoint> pointDictionary = new Dictionary<string, PathPoint>();

    [SerializeField]
    public List<PointDisplayInfo> visualPointsList = new List<PointDisplayInfo>();

    [SerializeField]
    public MarkerData markerData;
    public float checkInterval = 30f;
    private readonly object lockObject = new object();

    [Header("Territory Info")]
    public string territoryName;
    public string territoryAddress;

    private void Start()
    {
        if (markerData != null && markerData.connectedMarkers != null)
        {
            UpdatePoints();
        }
        else
        {
            Debug.LogWarning("MarkerData не назначен или не содержит связей");
        }

        StartCoroutine(PeriodicCheck());
    }

    private void OnValidate()
    {
        UpdatePoints();
        UpdateVisualDisplay();
    }

    private void FindAndAddPointsWithTag(string tag)
    {
        GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objectsWithTag)
        {
            if (!pointDictionary.ContainsKey(obj.name))
            {
                PathPoint newPoint = new PathPoint(obj.name, obj.transform.position, tag);
                pathPoints.Add(newPoint);
                pointDictionary[obj.name] = newPoint;
            }
        }
    }

    private void RemoveMissingPoints()
    {
        pathPoints.RemoveAll(point => !pointDictionary.ContainsKey(point.name));
    }

    private void UpdatePoints()
    {
        lock (lockObject)
        {
            pathPoints.Clear();
            pointDictionary.Clear();

            if (transform.childCount > 0)
            {
                foreach (Transform floor in transform)
                {
                    FindPointsInChildren(floor);
                }
            }
            else
            {
                FindAndAddPointsWithTag("HallwayPoint");
                FindAndAddPointsWithTag("RoomPoint");
                FindAndAddPointsWithTag("Hallway-RoomPoint");
                FindAndAddPointsWithTag("LayerPoint");
            }

            UpdateConnections();
            UpdateVisualDisplay();
        }
    }

    private void FindPointsInChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            if (child.CompareTag("HallwayPoint") ||
                child.CompareTag("RoomPoint") ||
                child.CompareTag("Hallway-RoomPoint") ||
                child.CompareTag("LayerPoint"))
            {
                if (!pointDictionary.ContainsKey(child.name))
                {
                    PathPoint newPoint = new PathPoint(child.name, child.position, child.tag);
                    pathPoints.Add(newPoint);
                    pointDictionary[child.name] = newPoint;
                }
            }

            if (child.childCount > 0)
            {
                FindPointsInChildren(child);
            }
        }
    }

    private void UpdateVisualDisplay()
    {
        visualPointsList.Clear();

        foreach (var point in pathPoints)
        {
            GameObject linkedObj = GameObject.Find(point.name);

            var displayInfo = new PointDisplayInfo
            {
                name = point.name,
                linkedObject = linkedObj,
                position = point.position,
                pointType = point.pointType
            };

            foreach (var edge in point.Edges)
            {
                GameObject targetObj = GameObject.Find(edge.TargetPoint.name);
                displayInfo.connections.Add(new EdgeDisplayInfo
                {
                    targetObject = targetObj,
                    time = edge.Time,
                    distance = edge.Distance
                });
            }

            visualPointsList.Add(displayInfo);
        }
    }

    private IEnumerator PeriodicCheck()
    {
        while (true)
        {
            yield return new WaitForSeconds(checkInterval);
            UpdatePoints();
        }
    }

    private void UpdateConnections()
    {
        ClearConnections();

        if (markerData == null)
        {
            Debug.LogError("MarkerData не назначен!");
            return;
        }

        if (markerData.connectedMarkers == null || markerData.connectedMarkers.Count == 0)
        {
            Debug.LogWarning("Нет данных о связях в MarkerData");
            return;
        }

        //Debug.Log($"Обновление связей из MarkerData (всего: {markerData.connectedMarkers.Count})");
        AddConnectionsFromMarkers();
    }

    private void ClearConnections()
    {
        foreach (var point in pathPoints)
        {
            point.Edges.Clear();
        }
    }

    private void AddConnectionsFromMarkers()
    {
        if (markerData == null || markerData.connectedMarkers == null) return;

        foreach (var marker in markerData.connectedMarkers)
        {
            if (marker.startMarker == null || marker.endMarker == null) continue;

            if (pointDictionary.TryGetValue(marker.startMarker.name, out var startPoint) &&
                pointDictionary.TryGetValue(marker.endMarker.name, out var endPoint))
            {
                AddEdge(startPoint, endPoint, marker.travelTime, marker.distance);
            }
        }
    }

    private void AddEdge(PathPoint startPoint, PathPoint endPoint, float travelTime, float distance)
    {
        startPoint.Edges.Add(new Edge(endPoint, travelTime, distance));
        endPoint.Edges.Add(new Edge(startPoint, travelTime, distance));
    }

    private SerializablePathPoint ConvertToSerializablePoint(PathPoint point)
    {
        SerializablePathPoint serializablePoint = new SerializablePathPoint
        {
            name = point.name,
            position = point.position,
            pointType = point.pointType
        };

        foreach (var edge in point.Edges)
        {
            serializablePoint.edges.Add(new SerializableEdge
            {
                targetPointName = edge.TargetPoint.name,
                time = edge.Time,
                distance = Vector3.Distance(point.position, edge.TargetPoint.position)
            });
        }

        return serializablePoint;
    }

    private void SavePointsToJson()
    {
        Debug.Log("Зарузка началась");
        TerritoryData territoryData = new TerritoryData
        {
            name = territoryName,
            address = territoryAddress,
            floors = new List<FloorData>()
        };

        bool hasFloors = transform.childCount > 0;

        if (hasFloors)
        {
            int floorIndex = 1;
            foreach (Transform floorTransform in transform)
            {
                FloorData floor = new FloorData
                {
                    floorName = string.IsNullOrEmpty(floorTransform.name) ? $"floor{floorIndex++}" : floorTransform.name
                };

                foreach (var point in pathPoints)
                {
                    GameObject pointObj = GameObject.Find(point.name);
                    if (pointObj != null && pointObj.transform.IsChildOf(floorTransform))
                    {
                        floor.points.Add(ConvertToSerializablePoint(point));
                    }
                }

                if (floor.points.Count > 0)
                {
                    territoryData.floors.Add(floor);
                }
                Debug.Log("Точка прошла");
            }
        }

        string pointsJson = JsonUtility.ToJson(territoryData, true);
        string pointsPath = Application.dataPath + "/Building/points.json";
        File.WriteAllText(pointsPath, pointsJson);
    }


    [ContextMenu("Сохранить в JSON")]
    private void SaveToJson()
    {
        SavePointsToJson();
    }

    [System.Serializable]
    private class Wrapper<T>
    {
        public List<T> Items;
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(Markers))]
public class MarkersEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        Markers script = (Markers)target;

        if (script.visualPointsList == null || script.visualPointsList.Count == 0)
        {
            EditorGUILayout.HelpBox("Нет данных о точках", MessageType.Info);
            return;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Точки навигации", EditorStyles.boldLabel);

        foreach (var point in script.visualPointsList)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(point.name, EditorStyles.boldLabel);
            point.linkedObject = (GameObject)EditorGUILayout.ObjectField(
                point.linkedObject,
                typeof(GameObject),
                true);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.LabelField($"Тип: {point.pointType}");
            EditorGUILayout.LabelField($"Позиция: {point.position}");

            if (point.connections.Count > 0)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Связи:", EditorStyles.miniBoldLabel);

                foreach (var conn in point.connections)
                {
                    EditorGUILayout.BeginHorizontal();
                    conn.targetObject = (GameObject)EditorGUILayout.ObjectField(
                        conn.targetObject,
                        typeof(GameObject),
                        true);

                    EditorGUILayout.LabelField($"Время: {conn.time}", GUILayout.Width(80));
                    EditorGUILayout.LabelField($"Расст.: {conn.distance}", GUILayout.Width(80));
                    EditorGUILayout.EndHorizontal();
                }
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }
    }
}
#endif
