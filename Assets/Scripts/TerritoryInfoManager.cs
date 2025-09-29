using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;

public class TerritoryInfoManager : MonoBehaviour
{
    [Header("UI References")]
    public Button switchButtonNext;
    public Button switchButtonBefore;
    public Text roomPointsText;
    public DataLoader dataLoader;
    public Text territoryNameText;
    public Text territoryAddressText;
    public RoomPointDropdownFiller roomPointDropdownFiller;
    
    [Header("Menus")]
    public GameObject beforeMenu;
    public GameObject currentMenu;
    public GameObject nextMenu;

    private TerritoryData _currentTerritory;

    [System.Serializable]
    private class TerritoryInfo
    {
        public string name;
        public string address;
    }

    public void InitializeWithTerritory(TerritoryData territory)
    {
        Debug.Log($"InitializeWithTerritory вызван. Территория: {(territory != null ? territory.TerritoryName : "null")}");
        _currentTerritory = territory;
        dataLoader.SetDataPath(territory.JsonFilePath);
       
        LoadAndDisplayTerritoryInfo();
        StartCoroutine(LoadAndDisplayRoomPoints());
    }

    private void LoadAndDisplayTerritoryInfo()
    {
        if (_currentTerritory == null) return;

        try
        {
            string json = File.ReadAllText(_currentTerritory.JsonFilePath);
            var territoryData = JsonUtility.FromJson<TerritoryNavigationData>(json);

            if (territoryNameText != null)
                territoryNameText.text = !string.IsNullOrEmpty(territoryData.name)
                    ? territoryData.name
                    : _currentTerritory.TerritoryName;

            if (territoryAddressText != null)
                territoryAddressText.text = !string.IsNullOrEmpty(territoryData.address)
                    ? territoryData.address
                    : "Адрес не указан";

            Debug.Log($"Данные территории загружены из основного файла: {_currentTerritory.JsonFilePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка загрузки основного файла территории: {e.Message}");

            if (territoryNameText != null)
                territoryNameText.text = _currentTerritory.TerritoryName;

            if (territoryAddressText != null)
                territoryAddressText.text = !string.IsNullOrEmpty(_currentTerritory.Address)
                    ? _currentTerritory.Address
                    : "Адрес не указан";
        }
    }

    private void Start()
    {
        Debug.Log("Метод Start вызван.");

        if (switchButtonNext != null)
            switchButtonNext.onClick.AddListener(() => SwitchMenu(currentMenu, nextMenu));
        if (switchButtonBefore != null)
            switchButtonBefore.onClick.AddListener(() => SwitchMenu(currentMenu, beforeMenu));
    }

    public void SwitchMenu(GameObject currentMenu, GameObject nextMenu)
    {
        Debug.Log($"SwitchMenu вызван. Текущее меню: {(currentMenu != null ? currentMenu.name : "null")}, Следующее меню: {(nextMenu != null ? nextMenu.name : "null")}");
        if (currentMenu != null) {
            roomPointDropdownFiller.OnEnterPage();
            currentMenu.SetActive(false);            
        }
        if (nextMenu != null) nextMenu.SetActive(true);
    }

    private IEnumerator LoadAndDisplayRoomPoints()
    {
        Debug.Log("LoadAndDisplayRoomPoints начал выполнение.");

        if (_currentTerritory == null || dataLoader == null)
        {
            Debug.LogError("Не инициализирована территория или dataLoader!");
            if (roomPointsText != null)
                roomPointsText.text = "Ошибка: данные не загружены";
            yield break;
        }

        yield return dataLoader.LoadAllData((success) =>
        {
            Debug.Log($"Callback LoadAllData вызван. Успех: {success}");

            if (success)
            {
                Debug.Log("Данные успешно загружены.");
                var roomPoints = GetRoomPoints();
                string textToDisplay = string.Join("\n", roomPoints);

                if (roomPointsText != null)
                {
                    roomPointsText.text = textToDisplay;
                    Debug.Log($"Выведено {roomPoints.Count} точек в roomPointsText");
                }
                else
                {
                    Debug.LogError("roomPointsText не назначен!");
                }
            }
            else
            {
                Debug.LogError("Не удалось загрузить данные.");
                if (roomPointsText != null)
                    roomPointsText.text = "Ошибка загрузки данных";
            }
        });
    }

    private List<string> GetRoomPoints()
    {
        Debug.Log("GetRoomPoints вызван.");

        try
        {
            var floorSummary = dataLoader.GetFloorPointsSummary();

            if (floorSummary == null || floorSummary.Count == 0)
            {
                Debug.LogWarning("Нет данных о точках по этажам");
                return new List<string> { "Нет данных о комнатах" };
            }

            var formattedOutput = new List<string> { };
            formattedOutput.AddRange(floorSummary);

            Debug.Log($"Получено {floorSummary.Count} этажей с комнатами");
            return formattedOutput;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Ошибка в GetRoomPoints: {ex.Message}");
            return new List<string> { $"Ошибка: {ex.Message}" };
        }
    }

    public void OnMenu1Activated()
    {
        Debug.Log("Метод OnMenu1Activated вызван. Menu1 активно.");

        if (_currentTerritory == null)
        {
            if (TerritoryDataHolder.SelectedTerritory != null)
            {
                Debug.Log($"TerritoryDataHolder.SelectedTerritory не null. Территория: {TerritoryDataHolder.SelectedTerritory.TerritoryName}");
                InitializeWithTerritory(TerritoryDataHolder.SelectedTerritory);
            }
            else
            {
                Debug.Log("TerritoryDataHolder.SelectedTerritory равна null.");
            }
        }
        else
        {
            Debug.Log("_currentTerritory уже инициализирована.");
        }
    }
}
