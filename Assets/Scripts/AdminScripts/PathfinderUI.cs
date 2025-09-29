using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using System.Linq;

public class PathfinderUI : MonoBehaviour
{
    [Header("UI Elements")]
    public InputField startPointInput;
    public InputField endPointInput;
    public Button findPathButton;
    public Text resultText;

    [Header("Components")]
    public PathLineDrawer pathLineDrawer;
    public XROrigin xrOrigin;

    private DataLoader _dataLoader;
    private Dictionary<string, List<(string Point, int Time, int Distance)>> _graph;

    private void Start()
    {
        findPathButton.onClick.AddListener(() => StartCoroutine(OnFindPathButtonClicked()));
    }

    

    private IEnumerator Initialize()
    {
        bool success = false;
        yield return _dataLoader.LoadAllData((result) => success = result);

        if (success)
        {
            _graph = _dataLoader.GetGraph();
            Debug.Log($"Система готова. Загружено {_graph.Count} точек");
            resultText.text = "Система готова. Загружено " + _graph.Count + " точек";

            // Вывод первого элемента и его связей
            if (_graph.Count > 0)
            {
                var firstPoint = _graph.Keys.First();
                var connections = _graph[firstPoint];

                string connectionsInfo = string.Join(", ", connections.Select(c => $"{c.Point} (Время: {c.Time}, Расстояние: {c.Distance})"));
                Debug.Log($"Первая точка: {firstPoint}, Связи: {connectionsInfo}");
                resultText.text += $"\nПервая точка: {firstPoint}, Связи: {connectionsInfo}";
            }
            else
            {
                Debug.Log("Нет загруженных точек.");
                resultText.text += "\nНет загруженных точек.";
            }
        }
        else
        {
            resultText.text = "Ошибка загрузки данных";
        }
    }

    private IEnumerator OnFindPathButtonClicked()
    {

        bool success = false;
        yield return _dataLoader.LoadAllData((result) => success = result);

        if (success)
        {
            _graph = _dataLoader.GetGraph();
            Debug.Log($"Система готова. Загружено {_graph.Count} точек");
            resultText.text = "Система готова. Загружено " + _graph.Count + " точек";
        }
        else
        {
            resultText.text = "Ошибка загрузки данных";
        }

        string startPoint = startPointInput.text.Trim();
        string endPoint = endPointInput.text.Trim();

        if (string.IsNullOrEmpty(startPoint) || string.IsNullOrEmpty(endPoint))
        {
            resultText.text = "Введите начальную и конечную точки";
            yield break;
        }

        var pathfinder = new AStar(_graph);
        var path = pathfinder.FindBestRoute(startPoint, endPoint);

        if (path.Count == 0)
        {
            resultText.text = "Путь для " + startPoint + " и " + endPoint + " не найден";
            pathLineDrawer.ClearPath();
            yield break;
        }

        resultText.text = $"Путь: {string.Join(" → ", path)}";
        yield return ProcessPath(path);
    }

    private IEnumerator ProcessPath(List<string> path)
    {
        // Перемещение XR Origin в стартовую точку
        if (_dataLoader.TryGetPointData(path[0], out var startPoint) && xrOrigin != null)
        {
            MoveXROriginToPoint(startPoint.position);
        }

        // Отрисовка пути
        var points = new List<Vector3>();
        foreach (var pointName in path)
        {
            if (_dataLoader.TryGetPointData(pointName, out var point))
            {
                points.Add(point.position);
            }
        }

        pathLineDrawer.DrawPath(points);
        yield return null;
    }

    private void MoveXROriginToPoint(Vector3 targetPosition)
    {
        var cameraOffset = xrOrigin.Camera.transform.position - xrOrigin.transform.position;
        cameraOffset.y -= 1.0f;
        xrOrigin.transform.position = targetPosition - cameraOffset;
        Debug.Log($"XR Origin перемещен в {targetPosition}");
    }
}