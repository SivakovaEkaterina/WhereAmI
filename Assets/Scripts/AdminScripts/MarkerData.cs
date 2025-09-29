using System.Collections.Generic;
using UnityEngine;
using UnityEditor; // Для работы с EditorUtility
using System.IO; // Для работы с файлами

[ExecuteInEditMode]
public class MarkerData : MonoBehaviour
{
    public List<ConnectedMarker> connectedMarkers = new List<ConnectedMarker>();

    // Вспомогательный класс для сериализации списка
    [System.Serializable]
    private class SerializedMarkerData
    {
        public List<ConnectedMarker> connectedMarkers;
    }

    public void OnValidate()
    {
        Debug.Log("OnValidate called");


        // Удаление невалидных элементов
        foreach (var marker in connectedMarkers.ToArray())
        {
            if (marker == null)
            {
                Debug.Log($"Removing marker: {marker}");
                if (marker != null && marker.lineRenderer != null)
                {
                    DestroyImmediate(marker.lineRenderer.gameObject);
                }
                connectedMarkers.Remove(marker);
            }
        }

        // Обработка и отрисовка линий
        foreach (var marker in connectedMarkers)
        {
            Debug.Log($"Processing marker: {marker}");
            if (marker.lineRenderer == null)
            {
                Debug.Log("Creating new LineRenderer");
                marker.lineRenderer = CreateLineRenderer(marker); // Создаём LineRenderer с настройками
            }
            else if (marker.HasLineTypeChanged())
            {
                // Обновляем настройки LineRenderer, если тип линии изменился
                LineSettings settings = LineTemplate.GetSettings(marker.lineType);
                marker.lineRenderer.startWidth = settings.startWidth;
                marker.lineRenderer.endWidth = settings.endWidth;
                marker.lineRenderer.startColor = settings.startColor;
                marker.lineRenderer.endColor = settings.endColor;
                marker.lineRenderer.material = settings.material ?? new Material(Shader.Find("Sprites/Default"));

                // Обновляем слой, если тип линии изменился
                int layer = GetLayerByLineType(marker.lineType);
                if (layer != -1)
                {
                    marker.lineRenderer.gameObject.layer = layer;
                }
            }

            RedrawLine(marker); // Отрисовываем линию
        }

        // Удаление неиспользуемых дочерних объектов
        RemoveUnusedLineRenderers();
    }

    private void RemoveUnusedLineRenderers()
    {
        // Получаем все дочерние объекты с LineRenderer
        List<GameObject> lineObjects = new List<GameObject>();
        foreach (Transform child in transform)
        {
            if (child.GetComponent<LineRenderer>() != null)
            {
                lineObjects.Add(child.gameObject);
            }
        }

        // Проверяем, используется ли каждый LineRenderer в connectedMarkers
        foreach (var lineObject in lineObjects)
        {
            bool isUsed = false;
            foreach (var marker in connectedMarkers)
            {
                if (marker.lineRenderer != null && marker.lineRenderer.gameObject == lineObject)
                {
                    isUsed = true;
                    break;
                }
            }

            // Если LineRenderer не используется, удаляем его
            if (!isUsed)
            {
                Debug.Log($"Removing unused LineRenderer: {lineObject.name}");
                DestroyImmediate(lineObject);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            DrawLines(); // Отрисовка линий в режиме редактирования
        }
        else
        {
            // Отключаем линии в режиме игры
            foreach (var marker in connectedMarkers)
            {
                if (marker.lineRenderer != null)
                {
                    marker.lineRenderer.enabled = false;
                }
            }
        }
    }

    private void DrawLines()
    {
        foreach (var marker in connectedMarkers)
        {
            RedrawLine(marker);
        }
    }

    private void RedrawLine(ConnectedMarker marker)
    {
        if (marker.startMarker != null && marker.endMarker != null)
        {
            marker.lineRenderer.positionCount = 2;
            marker.lineRenderer.SetPosition(0, marker.startMarker.transform.position);
            marker.lineRenderer.SetPosition(1, marker.endMarker.transform.position);
        }
    }

    private LineRenderer CreateLineRenderer(ConnectedMarker marker)
    {
        // Получаем настройки для типа линии
        LineSettings settings = LineTemplate.GetSettings(marker.lineType);

        // Создаём объект для LineRenderer
        string lineName = $"Line_{marker.startMarker.name}_to_{marker.endMarker.name}";
        GameObject lineObject = new GameObject(lineName);

        // Находим или создаём объект LineWay
        GameObject lineWay = GameObject.Find("LineWay");
        if (lineWay == null)
        {
            lineWay = new GameObject("LineWay");
        }

        // Перемещаем LineRenderer в объект LineWay
        lineObject.transform.SetParent(lineWay.transform);

        // Назначаем слой в зависимости от типа линии
        int layer = GetLayerByLineType(marker.lineType);
        if (layer != -1) // Проверяем, что слой существует
        {
            lineObject.layer = layer;
        }
        else
        {
            Debug.LogWarning($"Layer for LineType '{marker.lineType}' does not exist. Please create it in Tags and Layers.");
        }

        // Добавляем и настраиваем LineRenderer
        LineRenderer lineRenderer = lineObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = settings.startWidth;
        lineRenderer.endWidth = settings.endWidth;
        lineRenderer.startColor = settings.startColor;
        lineRenderer.endColor = settings.endColor;
        lineRenderer.material = settings.material ?? new Material(Shader.Find("Sprites/Default"));

        return lineRenderer;
    }

    private int GetLayerByLineType(LineType lineType)
    {
        switch (lineType)
        {
            case LineType.RedCorridor:
                return LayerMask.NameToLayer("Line_Red");
            case LineType.GreenAuditoriumCorridor:
                return LayerMask.NameToLayer("Line_Green");
            case LineType.BlueStairs:
                return LayerMask.NameToLayer("Line_Blue");
            case LineType.YellowAuditorium:
                return LayerMask.NameToLayer("Line_Yellow");
            default:
                return LayerMask.NameToLayer("Default"); // Если слой не найден
        }
    }

    // Метод для удаления линии
    public void RemoveLine(GameObject start, GameObject end)
    {
        for (int i = connectedMarkers.Count - 1; i >= 0; i--)
        {
            var marker = connectedMarkers[i];
            if (marker.startMarker == start && marker.endMarker == end)
            {
                if (marker.lineRenderer != null)
                {
                    DestroyImmediate(marker.lineRenderer.gameObject);
                }
                connectedMarkers.RemoveAt(i);
                Debug.Log($"Line between {start.name} and {end.name} removed.");
            }
        }
    }
}