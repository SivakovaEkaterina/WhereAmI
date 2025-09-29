using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using System;

public class SecondPointManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject singleDropdownLayout;
    public GameObject dualDropdownsLayout;

    [Header("Dropdown References")]
    public Dropdown singlePointDropdown;
    public Dropdown floorDropdown;
    public Dropdown pointDropdown;

    [Header("Настройки")]
    public Text targetTextField;
    public InputField userInputField;

    [Header("Объекты страниц")]
    public GameObject beforeMenu;
    public GameObject currentMenu;
    public GameObject nextMenu;

    [Header("Кнопки")]
    public Button switchButtonNext;
    public Button switchButtonBefore;
    public Button switchChangeButtonBefore;

    private DataLoader _dataLoader;
    private Dropdown _currentActiveDropdown;

    private void Start()
    {
        _dataLoader = FindObjectOfType<DataLoader>();
        if (_dataLoader == null)
        {
            Debug.LogError("DataLoader не найден в сцене.");
            return;
        }
        targetTextField.text = PathData.StartPoint;
        InitializeDropdowns();
        SetupInputField();
        SetupButtons();
    }

    private void InitializeDropdowns()
    {
        singleDropdownLayout.SetActive(false);
        dualDropdownsLayout.SetActive(false);

        var floorNames = _dataLoader.GetFloorNames();

        if (floorNames.Count == 1)
        {
            SetupSingleDropdown();
        }
        else
        {
            SetupDualDropdowns(floorNames);
        }
    }

    private void SetupDualDropdowns(List<string> floorNames)
    {
        dualDropdownsLayout.SetActive(true);
        _currentActiveDropdown = pointDropdown;

        // Настройка dropdown для этажей
        floorDropdown.ClearOptions();
        var floorOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Этаж") };
        floorOptions.AddRange(floorNames.Select(f => new Dropdown.OptionData(f)));
        floorDropdown.AddOptions(floorOptions);

        // Настройка dropdown для точек
        pointDropdown.ClearOptions();
        var pointOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Точка") };
        pointDropdown.AddOptions(pointOptions);

        // Обработчики событий
        pointDropdown.onValueChanged.AddListener((index) => {
            if (index > 0) UpdateEndPoint();
        });

        floorDropdown.onValueChanged.AddListener((index) => {
            if (index > 0) UpdatePointDropdown(floorDropdown.options[index].text);
        });

        if (floorNames.Count > 0)
        {
            UpdatePointDropdown(floorNames[0]);
        }
    }

    private void SetupSingleDropdown()
    {
        singleDropdownLayout.SetActive(true);
        _currentActiveDropdown = singlePointDropdown;

        var points = GetRoomPoints();
        singlePointDropdown.ClearOptions();

        var singleOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Выбрать вручную") };
        singleOptions.AddRange(points.Select(p => new Dropdown.OptionData(p)));
        singlePointDropdown.AddOptions(singleOptions);

        singlePointDropdown.onValueChanged.AddListener((index) => {
            if (index > 0) UpdateEndPoint();
        });
    }

    private void UpdatePointDropdown(string floorName)
    {
        var points = _dataLoader.GetPointsByFloor(floorName)
            .Where(p => p.pointType == "RoomPoint")
            .OrderBy(p => ExtractThreeDigitNumber(p.name))
            .Select(p => p.name)
            .ToList();

        pointDropdown.ClearOptions();
        var pointOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Точка") };
        pointOptions.AddRange(points.Select(p => new Dropdown.OptionData(p)));
        pointDropdown.AddOptions(pointOptions);

        if (points.Count > 0)
        {
            UpdateEndPoint();
        }
    }

    private List<string> GetRoomPoints()
    {
        List<string> points = new List<string>();

        var graph = _dataLoader.GetGraph();
        foreach (var pointName in graph.Keys)
        {
            if (_dataLoader.TryGetPointData(pointName, out var point) && point.pointType == "RoomPoint")
            {
                points.Add(point.name);
            }
        }

        points.Sort((a, b) => {
            int numA = ExtractThreeDigitNumber(a);
            int numB = ExtractThreeDigitNumber(b);
            return numA != numB ? numA.CompareTo(numB) : string.Compare(a, b, StringComparison.Ordinal);
        });

        return points;
    }

    private int ExtractThreeDigitNumber(string pointName)
    {
        string numStr = new string(pointName.Take(3).Where(char.IsDigit).ToArray());
        return numStr.Length == 3 && int.TryParse(numStr, out int num) ? num : 0;
    }

    private void UpdateEndPoint()
    {
        string selectedPoint = GetSelectedPoint();
        if (!string.IsNullOrEmpty(selectedPoint))
        {
            PathData.EndPoint = selectedPoint;
            //Debug.Log($"Конечная точка обновлена: {PathData.EndPoint}");
        }
    }

    private string GetSelectedPoint()
    {
        if (_currentActiveDropdown == null || _currentActiveDropdown.value == 0)
            return string.Empty;

        return _currentActiveDropdown.options[_currentActiveDropdown.value].text;
    }

    private void SetupInputField()
    {
        if (userInputField != null)
        {
            userInputField.onValueChanged.AddListener(OnInputFieldChanged);
        }
        else
        {
            Debug.LogError("Поле для ввода текста не назначено.");
        }
    }

    private void OnInputFieldChanged(string newText)
    {
        if (_dataLoader.TryGetPointData(newText, out var point) && point.pointType == "RoomPoint")
        {
            PathData.EndPoint = newText;
            Debug.Log($"Конечная точка обновлена через поле ввода: {PathData.EndPoint}");
        }
    }

    private void SetupButtons()
    {
        if (switchButtonNext != null)
            switchButtonNext.onClick.AddListener(() => SwitchMenu(currentMenu, nextMenu));
        if (switchButtonBefore != null)
            switchButtonBefore.onClick.AddListener(() => SwitchMenu(currentMenu, beforeMenu));
        if (switchChangeButtonBefore != null)
            switchChangeButtonBefore.onClick.AddListener(() => SwitchMenu(currentMenu, beforeMenu));
    }

    public void SwitchMenu(GameObject currentMenu, GameObject nextMenu)
    {
        //Debug.Log($"SwitchMenu вызван. Текущее меню: {(currentMenu != null ? currentMenu.name : "null")}, Следующее меню: {(nextMenu != null ? nextMenu.name : "null")}");
        if (currentMenu != null) currentMenu.SetActive(false);
        if (nextMenu != null) nextMenu.SetActive(true);
    }

    public void SetSelectedPoint(string pointName)
    {
        if (_currentActiveDropdown == null) return;

        int index = _currentActiveDropdown.options.FindIndex(option => option.text == pointName);
        if (index >= 0)
        {
            _currentActiveDropdown.value = index;
            UpdateEndPoint();
        }
    }
}
