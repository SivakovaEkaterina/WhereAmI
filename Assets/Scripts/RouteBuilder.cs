using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.UI;
using System;

public class RouteBuilder : MonoBehaviour
{
    [Header("AR Components")]
    public ARRaycastManager raycastManager;
    private List<ARRaycastHit> _arHits = new List<ARRaycastHit>();
    private float _floorHeight = 0f;

    [Header("Path Components")]
    public PathLineDrawer pathLineDrawer;
    public XROrigin xrOrigin;

    [Header("Data Loader")]
    public DataLoader dataLoader;

    [Header("Navigation")]
    public Button switchButtonBefore;
    public Button switchButtonStop;
    public GameObject beforeMenu;
    public GameObject currentMenu;

    [Header("Metrics")]
    public Text timeText;
    public Text distanceText;

    private Dictionary<string, List<(string Point, int Time, int Distance)>> _graph;
    private List<string> _currentPath = new List<string>();
    private List<Vector3> _currentWorldPoints = new List<Vector3>();

    private void OnEnable()
    {
        dataLoader = FindObjectOfType<DataLoader>();
        StartCoroutine(InitializeAndBuildRoute());

        if (switchButtonBefore != null) switchButtonBefore.onClick.AddListener(SwitchPages);
        if (switchButtonStop != null) switchButtonStop.onClick.AddListener(SwitchPages);
    }

    private IEnumerator InitializeAndBuildRoute()
    {
        yield return LoadGraphData();

        if (_graph == null || _graph.Count == 0)
        {
            Debug.LogError("Граф маршрутов не загружен");
            yield break;
        }

        yield return CalculateAndDisplayPath();
    }

    private IEnumerator LoadGraphData()
    {
        bool success = false;
        yield return dataLoader.LoadAllData((result) => success = result);

        if (success)
        {
            _graph = dataLoader.GetGraph();
            Debug.Log($"Граф загружен. Точек: {_graph.Count}");
        }
        else
        {
            Debug.LogError("Ошибка загрузки данных графа");
        }
    }

    private IEnumerator CalculateAndDisplayPath()
    {
        string startPoint = PathData.StartPoint;
        string endPoint = PathData.EndPoint;

        if (string.IsNullOrEmpty(startPoint) || string.IsNullOrEmpty(endPoint))
        {
            Debug.LogError("Не заданы начальная или конечная точка");
            yield break;
        }

        _currentPath = FindPath(startPoint, endPoint);

        if (_currentPath.Count == 0)
        {
            Debug.Log($"Путь между {startPoint} и {endPoint} не найден");
            pathLineDrawer.ClearPath();
            yield break;
        }

        UpdateRouteMetrics(_currentPath);
        yield return PrepareWorldPoints();
    }

    private IEnumerator PrepareWorldPoints()
    {
        _currentWorldPoints.Clear();

        foreach (var pointName in _currentPath)
        {
            if (dataLoader.TryGetPointData(pointName, out var pointData))
            {
                _currentWorldPoints.Add(pointData.position);
            }
        }

        UpdatePathWithHeight();
        yield return null;
    }

    private void UpdatePathWithHeight()
    {
        if (_currentWorldPoints.Count == 0) return;

        var adjustedPoints = new List<Vector3>();
        float heightOffset = 0.5f; // Смещение выше точки

        foreach (var point in _currentWorldPoints)
        {
            adjustedPoints.Add(new Vector3(
                point.x,
                point.y - heightOffset,
                point.z
            ));
        }

        if (_currentPath.Count >= 2)
        {
            if (dataLoader.TryGetPointData(_currentPath[0], out var startPoint) &&
                dataLoader.TryGetPointData(_currentPath[1], out var nextPoint))
            {
                MoveUserToStartPoint(
                    new Vector3(startPoint.position.x, startPoint.position.y + heightOffset, startPoint.position.z),
                    new Vector3(nextPoint.position.x, nextPoint.position.y + heightOffset, nextPoint.position.z)
                );
            }
        }

        pathLineDrawer.DrawPath(adjustedPoints);
    }

    private List<string> FindPath(string start, string end)
    {
        var pathfinder = new AStar(_graph);
        return pathfinder.FindBestRoute(start, end);
    }

    private void MoveUserToStartPoint(Vector3 startPos, Vector3 nextPos)
    {
        var cameraOffset = xrOrigin.Camera.transform.position - xrOrigin.transform.position;
        cameraOffset.y = 0; // Убрали вертикальное смещение

        xrOrigin.transform.position = startPos - cameraOffset;

        Vector3 direction = (nextPos - startPos).normalized;
        if (direction != Vector3.zero)
        {
            xrOrigin.MatchOriginUpCameraForward(Vector3.up, direction);
        }
    }

    private void UpdateRouteMetrics(List<string> path)
    {
        int totalTimeSeconds = 0; // Теперь работаем с секундами
        int totalDistance = 0;

        for (int i = 0; i < path.Count - 1; i++)
        {
            var connections = _graph[path[i]];
            var connection = connections.FirstOrDefault(c => c.Point == path[i + 1]);

            totalTimeSeconds += connection.Time; // Предполагаем, что Time теперь в секундах
            totalDistance += connection.Distance;
        }

        // Форматирование времени
        string timeTextFormatted;
        if (totalTimeSeconds < 60)
        {
            timeTextFormatted = "<1 мин"; // Меньше минуты
        }
        else
        {
            int minutes = (int)Math.Round(totalTimeSeconds / 60.0); // Округляем до минут
            timeTextFormatted = $"{minutes} мин";
        }

        // Обновление UI
        if (timeText != null) timeText.text = timeTextFormatted;
        if (distanceText != null) distanceText.text = $"{totalDistance} м";
    }


    private void SwitchPages()
    {
        if (currentMenu != null) currentMenu.SetActive(false);
        if (beforeMenu != null) beforeMenu.SetActive(true);
    }
}
