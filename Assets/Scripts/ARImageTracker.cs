using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARImageTracker : MonoBehaviour
{
    [Header("AR Components")]
    public ARTrackedImageManager imageManager;
    public Text recognitionResultText;

    [Header("Data")]
    public DataLoader dataLoader; // Ссылка на DataLoader

    [Header("Navigation")]
    public GameObject beforeMenu;
    public GameObject currentMenu;
    public GameObject nextMenu;
    public Button switchButtonNext;
    public Button switchButtonBefore;

    private void Start()
    {
        if (switchButtonNext != null)
            switchButtonNext.onClick.AddListener(() => SwitchMenu(currentMenu, nextMenu, 0));
        if (switchButtonBefore != null)
            switchButtonBefore.onClick.AddListener(() => SwitchMenu(currentMenu, beforeMenu, 1));
    }

    public void SwitchMenu(GameObject currentMenu, GameObject nextMenu, int back)
    {
        if (back == 0 && string.IsNullOrEmpty(PathData.StartPoint))
        {
            recognitionResultText.text = "Вы не выбрали первую точку!";
            return;
        }
        //Debug.Log($"SwitchMenu вызван. Текущее меню: {(currentMenu != null ? currentMenu.name : "null")}, Следующее меню: {(nextMenu != null ? nextMenu.name : "null")}");
        if (currentMenu != null) currentMenu.SetActive(false);
        if (nextMenu != null) nextMenu.SetActive(true);
    }
    private void OnEnable() => imageManager.trackedImagesChanged += OnImageChanged;
    private void OnDisable() => imageManager.trackedImagesChanged -= OnImageChanged;

    private void OnImageChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var trackedImage in args.added)
            CheckAndSetStartPoint(trackedImage);

        foreach (var trackedImage in args.updated)
            if (trackedImage.trackingState == TrackingState.Tracking)
                CheckAndSetStartPoint(trackedImage);

        foreach (var trackedImage in args.removed)
            ClearDisplay();
    }

    private void CheckAndSetStartPoint(ARTrackedImage image)
    {
        string imageName = image.referenceImage.name;
        recognitionResultText.text = $"Распознано: {imageName}";
        Debug.Log($"AR система обнаружила: {imageName}");

        // Проверяем, есть ли точка с таким именем в DataLoader
        if (dataLoader != null && dataLoader.TryGetPointData(imageName, out var pointData))
        {
            // Если это точка типа RoomPoint - устанавливаем как стартовую
            if (pointData.pointType == "RoomPoint")
            {
                PathData.StartPoint = imageName;
                Debug.Log($"Установлена стартовая точка: {imageName}");
                recognitionResultText.text += $"\n(Стартовая точка установлена)";
            }
        }
    }

    private void ClearDisplay()
    {
        recognitionResultText.text = "";
    }
}
