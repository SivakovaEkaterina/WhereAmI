using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class MarkerDataPairEditorWindow : EditorWindow
{
    private string searchString = ""; // Строка для поиска объектов
    private LineType lineType = LineType.RedCorridor; // Тип линии по умолчанию
    private List<string> pairsToCreate = new List<string>(); // Список пар для создания

    [MenuItem("Tools/Marker Data Pair Editor")]
    public static void ShowWindow()
    {
        // Открываем окно
        GetWindow<MarkerDataPairEditorWindow>("Marker Data Pair Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Create Connections Between Markers by Name", EditorStyles.boldLabel);

        // Поле для ввода строки поиска
        searchString = EditorGUILayout.TextField("Search for Start Markers", searchString);

        // Кнопка для поиска объектов
        if (GUILayout.Button("Find Pairs"))
        {
            FindPairs();
        }

        // Отображение найденных пар
        if (pairsToCreate.Count > 0)
        {
            GUILayout.Label("Pairs to Create:", EditorStyles.boldLabel);
            foreach (var pair in pairsToCreate)
            {
                GUILayout.Label(pair);
            }

            // Выбор типа линии
            lineType = (LineType)EditorGUILayout.EnumPopup("Line Type", lineType);

            // Кнопка для создания линий
            if (GUILayout.Button("Create Lines"))
            {
                CreateLines();
            }
        }
        else
        {
            GUILayout.Label("No pairs found.");
        }
    }

    private void FindPairs()
    {
        pairsToCreate.Clear();

        string[] tags = { "RoomPoint", "LayerPoint", "HallwayPoint", "Hallway-RoomPoint" };

        foreach (var tag in tags)
        {
            GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag(tag);
            foreach (var obj in taggedObjects)
            {
                if (obj.name.StartsWith(searchString))
                {
                    string[] parts = obj.name.Split('-');
                    if (parts.Length < 2)
                    {
                        Debug.LogWarning($"Object name '{obj.name}' does not contain a valid separator.");
                        continue;
                    }

                    string endMarkerName = parts[1].Trim();
                    GameObject endMarker = GameObject.Find(endMarkerName);

                    if (endMarker != null)
                    {
                        pairsToCreate.Add($"{obj.name} -> {endMarker.name}");
                    }
                    else
                    {
                        Debug.LogWarning($"End marker '{endMarkerName}' not found.");
                    }
                }
            }
        }
    }

    private void CreateLines()
    {
        if (pairsToCreate.Count == 0)
        {
            Debug.LogError("No valid pairs found!");
            return;
        }

        // Находим компонент MarkerData на сцене
        MarkerData markerData = FindObjectOfType<MarkerData>();
        if (markerData == null)
        {
            Debug.LogError("No MarkerData component found in the scene!");
            return;
        }

        // Создаём линии для каждой пары
        foreach (var pair in pairsToCreate)
        {
            string[] pairNames = pair.Split(new[] { " -> " }, System.StringSplitOptions.None);
            string startMarkerName = pairNames[0];
            string endMarkerName = pairNames[1];

            // Находим объекты по именам
            GameObject startMarker = GameObject.Find(startMarkerName);
            GameObject endMarker = GameObject.Find(endMarkerName);

            if (startMarker == null || endMarker == null)
            {
                Debug.LogError($"Could not find objects for pair: {pair}");
                continue;
            }

            // Проверка на дубликаты
            if (IsLineAlreadyExists(markerData, startMarker, endMarker))
            {
                Debug.LogWarning($"Line between {startMarker.name} and {endMarker.name} already exists!");
                continue;
            }

            // Создаём новую линию
            ConnectedMarker newMarker = new ConnectedMarker
            {
                startMarker = startMarker,
                endMarker = endMarker,
                lineType = lineType
            };

            // Добавляем линию в список
            markerData.connectedMarkers.Add(newMarker);

            // Вручную вызываем OnValidate, чтобы создать LineRenderer
            markerData.OnValidate();

            // Обновляем сцену
            EditorUtility.SetDirty(markerData);
            Debug.Log($"Line created between {startMarker.name} and {endMarker.name}");
        }

        // Очищаем список после создания линий
        pairsToCreate.Clear();
    }

    private bool IsLineAlreadyExists(MarkerData markerData, GameObject start, GameObject end)
    {
        foreach (var marker in markerData.connectedMarkers)
        {
            if (marker.startMarker == start && marker.endMarker == end)
            {
                return true;
            }
        }
        return false;
    }
}