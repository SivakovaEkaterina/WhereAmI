using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;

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
public class FloorData
{
    public string floorName;
    public List<SerializablePathPoint> points = new List<SerializablePathPoint>();
}

[System.Serializable]
public class TerritoryNavigationData
{
    public string name;
    public string address;
    public List<FloorData> floors = new List<FloorData>();
}

public class DataLoader : MonoBehaviour
{
    private Dictionary<string, SerializablePathPoint> _pointsData;
    private Dictionary<string, List<(string Point, int Time, int Distance)>> _graph;
    private string _dataPath;
    private TerritoryNavigationData _territoryData;

    public void SetDataPath(string path)
    {
        _dataPath = path;
    }

    public IEnumerator LoadAllData(Action<bool> onComplete)
    {
        string filePath = _dataPath;

        string json;
        try
        {
            json = File.ReadAllText(filePath);
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка чтения файла: {e.Message}");
            onComplete?.Invoke(false);
            yield break;
        }

        try
        {
            _territoryData = JsonUtility.FromJson<TerritoryNavigationData>(json);
            ProcessLoadedData();
            //LogFloorInfo(); // Добавляем логирование информации о этажах
            onComplete?.Invoke(true);
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка десериализации: {e.Message}");
            onComplete?.Invoke(false);
        }
    }

    private void ProcessLoadedData()
    {
        _pointsData = new Dictionary<string, SerializablePathPoint>();
        _graph = new Dictionary<string, List<(string, int, int)>>();

        // Обрабатываем точки с этажей
        foreach (var floor in _territoryData.floors)
        {
            foreach (var point in floor.points)
            {
                AddPointToStructures(point);
            }
        }
    }

    private void AddPointToStructures(SerializablePathPoint point)
    {
        _pointsData[point.name] = point;

        var edges = new List<(string, int, int)>();
        foreach (var edge in point.edges)
        {
            edges.Add((edge.targetPointName, (int)edge.time, (int)edge.distance));
        }
        _graph[point.name] = edges;
    }

    private void LogFloorInfo()
    {
        Debug.Log($"=== Загружено {_territoryData.floors.Count} этажей ===");

        foreach (var floor in _territoryData.floors)
        {
            Debug.Log($"Этаж: {floor.floorName} (точек: {floor.points.Count})");

            // Логируем первые 3 точки на этаже
            int pointsToLog = Mathf.Min(3, floor.points.Count);
            for (int i = 0; i < pointsToLog; i++)
            {
                var point = floor.points[i];
                Debug.Log($"  Точка {i + 1}: {point.name} (тип: {point.pointType}, связей: {point.edges.Count})");
            }

            if (floor.points.Count > 3)
            {
                Debug.Log($"  ... и ещё {floor.points.Count - 3} точек");
            }
        }

    }

    public bool TryGetPointData(string pointName, out SerializablePathPoint point)
    {
        return _pointsData.TryGetValue(pointName, out point);
    }

    public Dictionary<string, List<(string Point, int Time, int Distance)>> GetGraph()
    {
        return _graph;
    }

    // Новый метод для получения точек по этажу
    public List<SerializablePathPoint> GetPointsByFloor(string floorName)
    {
        foreach (var floor in _territoryData.floors)
        {
            if (floor.floorName == floorName)
            {
                return floor.points;
            }
        }
        return new List<SerializablePathPoint>();
    }

    // Новый метод для получения списка этажей
    public List<string> GetFloorNames()
    {
        List<string> names = new List<string>();
        foreach (var floor in _territoryData.floors)
        {
            names.Add(floor.floorName);
        }
        return names;
    }

    // Возвращает список строк в формате "Этаж - точка1, точка2, ..."
    public List<string> GetFloorPointsSummary()
    {
        var summary = new List<string>();

        // Обрабатываем этажи из JSON
        foreach (var floor in _territoryData.floors)
        {
            // Фильтруем только RoomPoint (если нужно все точки - уберите Where)
            var pointNames = floor.points
                .Where(p => p.pointType == "RoomPoint")
                .Select(p => p.name)
                .ToList();

            if (pointNames.Count > 0)
            {
                summary.Add($"{floor.floorName} - {string.Join(", ", pointNames)}");
            }
        }

        return summary;
    }

}
