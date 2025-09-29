using UnityEngine;
using UnityEditor;

public class MarkerDataEditorWindow : EditorWindow
{
    private GameObject startMarker;
    private GameObject endMarker;
    private LineType lineType = LineType.RedCorridor; // Тип линии по умолчанию

    [MenuItem("Tools/Marker Data Editor")]
    public static void ShowWindow()
    {
        // Открываем окно
        GetWindow<MarkerDataEditorWindow>("Marker Data Editor");
    }

    private void OnGUI()
    {
        Repaint(); // Автоматическое обновление окна
        GUILayout.Label("Select Markers and Manage Lines", EditorStyles.boldLabel);

        // Поля для выбора объектов
        startMarker = (GameObject)EditorGUILayout.ObjectField("Start Marker", startMarker, typeof(GameObject), true);
        endMarker = (GameObject)EditorGUILayout.ObjectField("End Marker", endMarker, typeof(GameObject), true);

        // Выбор типа линии
        lineType = (LineType)EditorGUILayout.EnumPopup("Line Type", lineType);

        // Кнопка для создания линии
        if (GUILayout.Button("Create Line"))
        {
            CreateLineBetweenMarkers();
        }

        // Кнопка для удаления линии
        if (GUILayout.Button("Remove Line"))
        {
            RemoveLineBetweenMarkers();
        }
    }

    private void CreateLineBetweenMarkers()
    {
        if (startMarker == null || endMarker == null)
        {
            Debug.LogError("Start Marker and End Marker must be assigned!");
            return;
        }

        // Находим компонент MarkerData на сцене
        MarkerData markerData = FindObjectOfType<MarkerData>();
        if (markerData == null)
        {
            Debug.LogError("No MarkerData component found in the scene!");
            return;
        }

        // Проверка на дубликаты
        if (IsLineAlreadyExists(markerData, startMarker, endMarker) || IsLineAlreadyExists(markerData, endMarker, startMarker))
        {
            Debug.LogWarning("Line between these markers already exists!");
            return;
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
        Debug.Log("Line created between " + startMarker.name + " and " + endMarker.name);
    }

    private void RemoveLineBetweenMarkers()
    {
        if (startMarker == null || endMarker == null)
        {
            Debug.LogError("Start Marker and End Marker must be assigned!");
            return;
        }

        // Находим компонент MarkerData на сцене
        MarkerData markerData = FindObjectOfType<MarkerData>();
        if (markerData == null)
        {
            Debug.LogError("No MarkerData component found in the scene!");
            return;
        }

        // Удаляем линию
        markerData.RemoveLine(startMarker, endMarker);

        // Вручную вызываем OnValidate, чтобы обновить LineRenderer
        markerData.OnValidate();

        // Обновляем сцену
        EditorUtility.SetDirty(markerData);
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