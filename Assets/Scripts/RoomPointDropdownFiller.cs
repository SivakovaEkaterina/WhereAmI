using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using System;

public class RoomPointDropdownFiller : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject singleDropdownLayout;
    public GameObject dualDropdownsLayout;

    [Header("Dropdown References")]
    public Dropdown singleRoomDropdown;
    public Dropdown floorDropdown;
    public Dropdown roomDropdown;

    public DataLoader _dataLoader;
    private Dropdown _currentActiveDropdown;

    private void Start()
    {
        _dataLoader = FindObjectOfType<DataLoader>();
        if (_dataLoader == null)
        {
            Debug.LogError("DataLoader не найден на сцене!");
            return;
        }
    }

    public void OnEnterPage()
    {
        InitializeDropdowns();
        Debug.Log("Включили дропы");
    }

    public void InitializeDropdowns()
    {
        singleDropdownLayout.SetActive(false);
        dualDropdownsLayout.SetActive(false);

        var floorNames = _dataLoader.GetFloorNames();
        Debug.Log(floorNames[0]);

        if (floorNames.Count == 1)
        {
            SetupSingleDropdown(); // Если только один этаж, используем один выпадающий список
        }
        else
        {
            SetupDualDropdowns(floorNames); // Если несколько этажей, используем два выпадающих списка
        }
    }

    private void SetupDualDropdowns(List<string> floorNames)
    {
        Debug.Log("Включили дропы2");
        dualDropdownsLayout.SetActive(true);
        _currentActiveDropdown = roomDropdown;

        // Этажи с заголовком
        floorDropdown.ClearOptions();
        var floorOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Этаж") };
        floorOptions.AddRange(floorNames.Select(f => new Dropdown.OptionData(f)));
        floorDropdown.AddOptions(floorOptions);

        // Комнаты с заголовком
        roomDropdown.ClearOptions();
        var roomOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Комната") };
        roomDropdown.AddOptions(roomOptions);

        // Обработчики событий
        roomDropdown.onValueChanged.AddListener((index) =>
        {
            if (index > 0) UpdateStartPoint();
        });

        floorDropdown.onValueChanged.AddListener((index) =>
        {
            if (index > 0) UpdateRoomDropdown(floorDropdown.options[index].text);
        });

        if (floorNames.Count > 0)
        {
            UpdateRoomDropdown(floorNames[0]);
        }
    }

    private void SetupSingleDropdown()
    {
        Debug.Log("Включили дропы1");
        singleDropdownLayout.SetActive(true);
        _currentActiveDropdown = singleRoomDropdown;

        var roomPoints = GetRoomPoints();
        singleRoomDropdown.ClearOptions();

        // Единственный dropdown с заголовком
        var singleOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Выбрать вручную") };
        singleOptions.AddRange(roomPoints.Select(r => new Dropdown.OptionData(r)));
        singleRoomDropdown.AddOptions(singleOptions);

        singleRoomDropdown.onValueChanged.AddListener((index) =>
        {
            if (index > 0) UpdateStartPoint();
        });
    }

    private void UpdateStartPoint()
    {
        string selectedRoom = GetSelectedRoom();
        if (!string.IsNullOrEmpty(selectedRoom))
        {
            PathData.StartPoint = selectedRoom;
            Debug.Log($"Стартовая точка обновлена: {PathData.StartPoint}");
        }
    }

    private void UpdateRoomDropdown(string floorName)
    {
        var roomPoints = _dataLoader.GetPointsByFloor(floorName)
            .Where(p => p.pointType == "RoomPoint")
            .OrderBy(p => ExtractThreeDigitNumber(p.name))
            .Select(p => p.name)
            .ToList();

        roomDropdown.ClearOptions();
        var roomOptions = new List<Dropdown.OptionData> { new Dropdown.OptionData("Комната") };
        roomOptions.AddRange(roomPoints.Select(r => new Dropdown.OptionData(r)));
        roomDropdown.AddOptions(roomOptions);

        if (roomPoints.Count > 0)
        {
            UpdateStartPoint();
        }
    }

    private List<string> GetRoomPoints()
    {
        List<string> roomPoints = new List<string>();

        var graph = _dataLoader.GetGraph();
        foreach (var pointName in graph.Keys)
        {
            if (_dataLoader.TryGetPointData(pointName, out var point) && point.pointType == "RoomPoint")
            {
                roomPoints.Add(point.name);
            }
        }

        roomPoints.Sort((a, b) =>
        {
            int numA = ExtractThreeDigitNumber(a);
            int numB = ExtractThreeDigitNumber(b);
            return numA != numB ? numA.CompareTo(numB) : string.Compare(a, b, StringComparison.Ordinal);
        });

        return roomPoints;
    }

    private int ExtractThreeDigitNumber(string roomName)
    {
        string numStr = new string(roomName.Take(3).Where(char.IsDigit).ToArray());
        return numStr.Length == 3 && int.TryParse(numStr, out int num) ? num : 0;
    }

    public string GetSelectedRoom()
    {
        if (_currentActiveDropdown == null || _currentActiveDropdown.value == 0)
            return string.Empty;

        return _currentActiveDropdown.options[_currentActiveDropdown.value].text;
    }

    public void SetSelectedRoom(string roomName)
    {
        if (_currentActiveDropdown == null) return;

        int index = _currentActiveDropdown.options.FindIndex(option => option.text == roomName);
        if (index >= 0)
        {
            _currentActiveDropdown.value = index;
            UpdateStartPoint();
        }
    }
}
