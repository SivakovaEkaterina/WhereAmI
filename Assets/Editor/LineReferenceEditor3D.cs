using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class LineReferenceEditor3D : EditorWindow
{
    private LineRenderer selectedLine;
    private float referenceDistance = 1f;
    private float referenceTime = 1f;
    private MarkerData markerData;
    private Vector2 scrollPos;

    [MenuItem("Tools/3D Line Calculator")]
    public static void ShowWindow()
    {
        GetWindow<LineReferenceEditor3D>("3D Line Calculator");
    }

    private void OnEnable()
    {
        markerData = FindObjectOfType<MarkerData>();
        if (markerData == null)
        {
            GameObject go = new GameObject("MarkerData");
            markerData = go.AddComponent<MarkerData>();
        }
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        GUILayout.Label("3D Line Reference Settings", EditorStyles.boldLabel);

        selectedLine = (LineRenderer)EditorGUILayout.ObjectField("Reference Line", selectedLine, typeof(LineRenderer), true);
        referenceDistance = EditorGUILayout.FloatField("Reference Distance", referenceDistance);
        referenceTime = EditorGUILayout.FloatField("Reference Time", referenceTime);

        EditorGUILayout.Space(15);

        if (GUILayout.Button("Calculate 3D Distances", GUILayout.Height(30)))
        {
            Calculate3DDistances();
        }

        EditorGUILayout.Space(15);
        GUILayout.Label("Calculation Log:", EditorStyles.boldLabel);
        EditorGUILayout.EndScrollView();
    }

    private void Calculate3DDistances()
    {
        if (selectedLine == null)
        {
            Debug.LogError("No reference line selected!");
            return;
        }

        // Находим соединение с выбранной линией
        ConnectedMarker referenceMarker = FindMarkerForLine(selectedLine);
        if (referenceMarker == null) return;

        // Получаем реальное 3D расстояние
        float actual3DDistance = Get3DDistance(
            referenceMarker.startMarker.transform.position,
            referenceMarker.endMarker.transform.position
        );

        if (actual3DDistance <= Mathf.Epsilon)
        {
            Debug.LogError("Actual 3D distance is too small!");
            return;
        }

        // Устанавливаем референсные значения
        referenceMarker.distance = referenceDistance;
        referenceMarker.travelTime = referenceTime;

        // Рассчитываем коэффициент для всех осей
        float scaleFactor = referenceDistance / actual3DDistance;

        // Обновляем все соединения
        UpdateAllMarkers(referenceMarker, actual3DDistance, scaleFactor);

        Debug.Log($"3D calculation complete! Scale factor: {scaleFactor:F4}");
        EditorUtility.SetDirty(markerData);
    }

    private ConnectedMarker FindMarkerForLine(LineRenderer line)
    {
        foreach (var marker in markerData.connectedMarkers)
        {
            if (marker.lineRenderer == line)
                return marker;
        }
        Debug.LogError($"No marker found for line: {line.name}");
        return null;
    }

    private float Get3DDistance(Vector3 start, Vector3 end)
    {
        // Рассчитываем полное 3D расстояние между точками
        return Vector3.Distance(start, end);
    }

    private void UpdateAllMarkers(ConnectedMarker referenceMarker, float referenceActualDistance, float scaleFactor)
    {
        Vector3 refStart = referenceMarker.startMarker.transform.position;
        Vector3 refEnd = referenceMarker.endMarker.transform.position;

        foreach (var marker in markerData.connectedMarkers)
        {
            if (marker == referenceMarker) continue;

            if (marker.startMarker == null || marker.endMarker == null)
            {
                Debug.LogWarning($"Skipping marker with null points");
                continue;
            }

            Vector3 start = marker.startMarker.transform.position;
            Vector3 end = marker.endMarker.transform.position;

            // Полное 3D расстояние для текущего маркера
            float actualDist = Get3DDistance(start, end);

            // Применяем масштабирование
            marker.distance = actualDist * scaleFactor;
            marker.travelTime = referenceTime * (actualDist / referenceActualDistance);

            // Обновляем LineRenderer если нужно
            if (marker.lineRenderer != null)
            {
                marker.lineRenderer.SetPosition(0, start);
                marker.lineRenderer.SetPosition(1, end);
            }
        }
    }
}
