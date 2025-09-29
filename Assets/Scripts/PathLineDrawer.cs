using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PathLineDrawer : MonoBehaviour
{
    [Header("Основные настройки")]
    public GameObject arrowPrefab;
    public float spacing = 1.5f;
    public Vector3 rotationOffset = new Vector3(0, 180, 0);
    public float pathHeightOffset = 0.05f;

    [Header("Настройки пола")]
    public float heightAboveFloor = 0.1f; // Фиксированная высота над полом
    public bool autoDetectFloor = true;

    private GameObject _pathContainer;
    private List<GameObject> _arrows = new List<GameObject>();
    private List<Vector3> _originalWorldPathPoints;
    private Transform _cameraTransform;
    private GameObject _finalArrow;
    public ARPlaneManager _arPlaneManager;
    private float _floorYPosition;
    private bool _isFloorAdjusted;

    private void Start()
    {
        _cameraTransform = Camera.main.transform;

        if (autoDetectFloor)
        {
            _arPlaneManager = FindObjectOfType<ARPlaneManager>();
            if (_arPlaneManager == null)
                Debug.LogWarning("ARPlaneManager не найден. Автоопределение пола отключено.");
        }
    }

    public void DrawPath(List<Vector3> pathPoints)
    {
        ClearPath();
        _originalWorldPathPoints = new List<Vector3>(pathPoints);
        _isFloorAdjusted = false;

        if (autoDetectFloor)
            DetectFloorAndAdjustPath();
        else
            CreateArrows();
    }

    private void DetectFloorAndAdjustPath()
    {
        if (_arPlaneManager == null)
        {
            Debug.LogWarning("ARPlaneManager не доступен. Используется высота по умолчанию (0)");
            _floorYPosition = 0f;
            AdjustPathToFloor();
            return;
        }

        ARPlane floorPlane = null;
        float minHeight = float.MaxValue;

        foreach (var plane in _arPlaneManager.trackables)
        {
            if (plane.transform.position.y < minHeight)
            {
                minHeight = plane.transform.position.y;
                floorPlane = plane;
            }
        }

        if (floorPlane != null)
        {
            _floorYPosition = floorPlane.transform.position.y;
            AdjustPathToFloor();
        }
        else
        {
            Debug.LogWarning("Пол не обнаружен. Используется высота камеры - 1м");
            _floorYPosition = _cameraTransform.position.y - 1f;
            AdjustPathToFloor();
        }
    }

    private void AdjustPathToFloor()
    {
        if (_originalWorldPathPoints == null || _originalWorldPathPoints.Count == 0 || _isFloorAdjusted)
            return;

        float minPathY = _originalWorldPathPoints.Min(p => p.y);
        float yOffset = (_floorYPosition + heightAboveFloor) - minPathY;

        for (int i = 0; i < _originalWorldPathPoints.Count; i++)
        {
            Vector3 point = _originalWorldPathPoints[i];
            point.y += yOffset;
            _originalWorldPathPoints[i] = point;
        }

        CreateArrows();
        _isFloorAdjusted = true;
    }

    private void CreateArrows()
    {
        _pathContainer = new GameObject("PathContainer");
        _pathContainer.transform.SetParent(transform);

        float pathLength = CalculatePathLength(_originalWorldPathPoints);
        int requiredArrows = Mathf.FloorToInt(pathLength / spacing);

        // Очистка лишних стрелок
        while (_arrows.Count > requiredArrows)
        {
            Destroy(_arrows[_arrows.Count - 1]);
            _arrows.RemoveAt(_arrows.Count - 1);
        }

        // Создание недостающих стрелок
        while (_arrows.Count < requiredArrows)
        {
            GameObject arrow = Instantiate(arrowPrefab, Vector3.zero, Quaternion.identity, _pathContainer.transform);
            _arrows.Add(arrow);
        }

        UpdateArrowPositions(_originalWorldPathPoints);
        CreateFinalArrow();
    }

    private void CreateFinalArrow()
    {
        if (_originalWorldPathPoints.Count < 2) return;

        if (_finalArrow != null)
            Destroy(_finalArrow);

        Vector3 lastPoint = _originalWorldPathPoints[_originalWorldPathPoints.Count - 1];
        Vector3 prevPoint = _originalWorldPathPoints[_originalWorldPathPoints.Count - 2];
        Vector3 direction = (lastPoint - prevPoint).normalized;

        _finalArrow = Instantiate(arrowPrefab,
            lastPoint + new Vector3(0, pathHeightOffset, 0),
            Quaternion.LookRotation(direction) * Quaternion.Euler(rotationOffset),
            _pathContainer.transform);
    }

    public void RotatePathAroundUser(float angle, Vector3 userWorldPosition)
    {
        if (_originalWorldPathPoints == null || _arrows.Count == 0) return;

        var localPoints = _originalWorldPathPoints.Select(p => p - userWorldPosition).ToList();
        Quaternion rotation = Quaternion.Euler(0, angle, 0);

        for (int i = 0; i < localPoints.Count; i++)
        {
            localPoints[i] = rotation * localPoints[i];
        }

        _originalWorldPathPoints = localPoints.Select(p => p + userWorldPosition).ToList();
        UpdateArrowPositions(_originalWorldPathPoints);

        // Обновляем последнюю стрелку
        if (_finalArrow != null)
        {
            Vector3 lastPoint = _originalWorldPathPoints.Last();
            Vector3 prevPoint = _originalWorldPathPoints[_originalWorldPathPoints.Count - 2];
            Vector3 direction = (lastPoint - prevPoint).normalized;

            _finalArrow.transform.position = lastPoint + new Vector3(0, pathHeightOffset, 0);
            _finalArrow.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(rotationOffset);
        }
    }

    private void UpdateArrowPositions(List<Vector3> pathPoints)
    {
        for (int i = 0; i < _arrows.Count; i++)
        {
            float distance = i * spacing;
            Vector3 position = GetPositionAlongPath(distance, pathPoints);
            Vector3 nextPosition = GetPositionAlongPath(distance + 0.1f, pathPoints);

            position.y += pathHeightOffset;
            nextPosition.y += pathHeightOffset;

            Vector3 direction = (nextPosition - position).normalized;

            _arrows[i].transform.position = position;
            _arrows[i].transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(rotationOffset);
        }
    }

    private float CalculatePathLength(List<Vector3> points)
    {
        float length = 0;
        for (int i = 0; i < points.Count - 1; i++)
            length += Vector3.Distance(points[i], points[i + 1]);
        return length;
    }

    private Vector3 GetPositionAlongPath(float distance, List<Vector3> points)
    {
        float remainingDistance = distance;
        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 start = points[i];
            Vector3 end = points[i + 1];
            float segmentLength = Vector3.Distance(start, end);

            if (remainingDistance <= segmentLength)
                return Vector3.Lerp(start, end, remainingDistance / segmentLength);

            remainingDistance -= segmentLength;
        }
        return points.Last();
    }

    public void ClearPath()
    {
        if (_pathContainer != null)
            Destroy(_pathContainer);

        _arrows.Clear();

        if (_finalArrow != null)
        {
            Destroy(_finalArrow);
            _finalArrow = null;
        }
    }

    // Ручная установка уровня пола (если autoDetectFloor = false)
    public void SetManualFloorHeight(float floorY)
    {
        _floorYPosition = floorY;
        AdjustPathToFloor();
    }
}
