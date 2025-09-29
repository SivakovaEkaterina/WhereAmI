using UnityEngine;
using UnityEngine.UI;
using Unity.XR.CoreUtils;

public class PathRotator : MonoBehaviour
{
    [Header("References")]
    public Slider rotationSlider; // Диапазон задается в инспекторе
    public PathLineDrawer pathDrawer;
    public XROrigin xrOrigin;

    private float _previousSliderValue = 0f;
    private bool _isDragging = false;

    private void Start()
    {
        if (xrOrigin == null)
            xrOrigin = FindObjectOfType<XROrigin>();

        rotationSlider.onValueChanged.AddListener(OnSliderValueChanged);

        // Обработчики перетаскивания (оставляем для плавности)
        var eventTrigger = rotationSlider.GetComponent<UnityEngine.EventSystems.EventTrigger>() ??
                         rotationSlider.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

        var beginDragEntry = new UnityEngine.EventSystems.EventTrigger.Entry
        {
            eventID = UnityEngine.EventSystems.EventTriggerType.BeginDrag,
            callback = new UnityEngine.EventSystems.EventTrigger.TriggerEvent()
        };
        beginDragEntry.callback.AddListener((data) => { _isDragging = true; });

        var endDragEntry = new UnityEngine.EventSystems.EventTrigger.Entry
        {
            eventID = UnityEngine.EventSystems.EventTriggerType.EndDrag,
            callback = new UnityEngine.EventSystems.EventTrigger.TriggerEvent()
        };
        endDragEntry.callback.AddListener((data) => { _isDragging = false; });

        eventTrigger.triggers.Add(beginDragEntry);
        eventTrigger.triggers.Add(endDragEntry);
    }

    private void OnSliderValueChanged(float currentValue)
    {
        if (!_isDragging) return;

        // Вычисляем чистую дельту без учета оборотов
        float delta = currentValue - _previousSliderValue;

        // Применяем поворот
        if (pathDrawer != null && xrOrigin != null)
        {
            pathDrawer.RotatePathAroundUser(delta, xrOrigin.Camera.transform.position);
        }

        _previousSliderValue = currentValue;
    }

    public void ResetRotation()
    {
        rotationSlider.value = 0f;
        _previousSliderValue = 0f;

        // Принудительно обновляем путь
        if (pathDrawer != null && xrOrigin != null)
        {
            pathDrawer.RotatePathAroundUser(0f, xrOrigin.Camera.transform.position);
        }
    }
}
