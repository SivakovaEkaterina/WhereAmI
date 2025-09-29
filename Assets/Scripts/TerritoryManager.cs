using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Collections.Generic;
using UnityEngine.Events;

[System.Serializable]
public class TerritoryFullData
{
    public string name;
    public string address;
    public List<FloorData> floors;
    public List<SerializablePathPoint> generalPoints;
}

public class TerritoryManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Transform buttonContainer;
    public GameObject territoryButtonPairPrefab;
    public Button addBuildingButton;
    public Text statusText;
    public float statusDisplayTime = 2f;

    [Header("Navigation")]
    public GameObject currentMenu;
    public GameObject nextMenu;

    [Header("Dependencies")]
    public ARImageTracker arImageTracker;
    public TerritoryInfoManager territoryInfoManager;
    public ARLibraryLoader arLibraryLoader; // Явное объявление в инспекторе

    private string _territoriesPath;
    private List<TerritoryData> _territories = new List<TerritoryData>();
    private Coroutine _statusCoroutine;

    private void Awake()
    {
        Debug.Log("[TerritoryManager] Initializing TerritoryManager");
        _territoriesPath = Path.Combine(Application.persistentDataPath, "Territories");
        Debug.Log($"[TerritoryManager] Territories path: {_territoriesPath}");
        EnsureDirectoryExists(_territoriesPath);
    }

    private void Start()
    {
        Debug.Log("[TerritoryManager] Starting TerritoryManager");
        addBuildingButton.onClick.AddListener(() => {
            Debug.Log("[TerritoryManager] Add Territory button clicked");
            OnAddBuildingClicked();
        });
        InitializeTerritories();
    }

    private void EnsureDirectoryExists(string path)
    {
        if (!Directory.Exists(path))
        {
            Debug.Log($"[TerritoryManager] Creating directory: {path}");
            Directory.CreateDirectory(path);
        }
    }

    private void InitializeTerritories()
    {
        Debug.Log("[TerritoryManager] Initializing territories list");
        ScanExistingTerritories();
        CreateAllButtonPairs();
    }

    private bool IsValidTerritoryJson(string jsonPath)
    {
        try
        {
            Debug.Log($"[TerritoryManager] Validating JSON at: {jsonPath}");
            string jsonContent = File.ReadAllText(jsonPath);
            var territoryData = JsonUtility.FromJson<TerritoryFullData>(jsonContent);

            bool isValid = !string.IsNullOrEmpty(territoryData.name) &&
                          (territoryData.floors?.Count > 0 || territoryData.generalPoints?.Count > 0);

            Debug.Log($"[TerritoryManager] JSON validation result: {isValid}");
            return isValid;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[TerritoryManager] JSON validation failed: {e.Message}");
            return false;
        }
    }

    private void ScanExistingTerritories()
    {
        Debug.Log("[TerritoryManager] Scanning for existing territories");
        _territories.Clear();

        if (!Directory.Exists(_territoriesPath))
        {
            Debug.LogWarning("[TerritoryManager] Territories directory not found");
            return;
        }

        foreach (string directory in Directory.GetDirectories(_territoriesPath))
        {
            Debug.Log($"[TerritoryManager] Checking directory: {directory}");
            string jsonPath = Path.Combine(directory, "points.json");

            if (File.Exists(jsonPath))
            {
                Debug.Log($"[TerritoryManager] Found points.json at: {jsonPath}");
                if (IsValidTerritoryJson(jsonPath))
                {
                    Debug.Log($"[TerritoryManager] Adding valid territory: {Path.GetFileName(directory)}");
                    _territories.Add(new TerritoryData
                    {
                        TerritoryName = Path.GetFileName(directory),
                        JsonFilePath = jsonPath,
                        FolderPath = directory
                    });
                }
            }
            else
            {
                Debug.Log($"[TerritoryManager] No points.json found in: {directory}");
            }
        }
        Debug.Log($"[TerritoryManager] Found {_territories.Count} valid territories");
    }

    private void CreateAllButtonPairs()
    {
        Debug.Log($"[TerritoryManager] Creating UI buttons for {_territories.Count} territories");
        ClearButtonContainer();

        foreach (var territory in _territories.OrderBy(t => t.TerritoryName))
        {
            Debug.Log($"[TerritoryManager] Creating button pair for territory: {territory.TerritoryName}");

            var pair = Instantiate(territoryButtonPairPrefab, buttonContainer);
            Debug.Log($"[TerritoryManager] Instantiated button pair at: {pair.transform.position}");

            var textComponents = pair.GetComponentsInChildren<Text>(true);
            if (textComponents.Length > 0)
            {
                string displayName = Path.GetFileName(territory.FolderPath);
                textComponents[0].text = displayName;
                Debug.Log($"[TerritoryManager] Set button text to: {displayName}");
            }
            else
            {
                Debug.LogWarning("[TerritoryManager] No Text component found in button prefab");
            }

            var buttons = pair.GetComponentsInChildren<Button>();
            if (buttons.Length >= 2)
            {
                // Main button (select territory)
                buttons[0].onClick.AddListener(() => {
                    Debug.Log($"[TerritoryManager] Territory button clicked: {territory.TerritoryName}");
                    Debug.Log($"[TerritoryManager] Will pass this data to AR system:");
                    Debug.Log($"- Name: {territory.TerritoryName}");
                    Debug.Log($"- JSON Path: {territory.JsonFilePath}");
                    Debug.Log($"- Folder Path: {territory.FolderPath}");
                    Debug.Log($"[TerritoryManager] Expecting AR system to load:");
                    Debug.Log($"- Floor plans: {(File.Exists(Path.Combine(territory.FolderPath, "floors.json")) ? "Exists" : "Missing")}");
                    Debug.Log($"- AR Markers: {(File.Exists(Path.Combine(territory.FolderPath, "ar_data.zip")) ? "Exists" : "Missing")}");

                    SelectTerritory(territory);
                });

                // Delete button
                buttons[1].onClick.AddListener(() => {
                    Debug.Log($"[TerritoryManager] Delete button clicked for: {territory.TerritoryName}");
                    Debug.Log($"[TerritoryManager] Will attempt to delete:");
                    Debug.Log($"- Folder: {territory.FolderPath}");
                    Debug.Log($"- JSON: {territory.JsonFilePath}");

                    DeleteTerritory(pair, territory);
                });
            }
            else
            {
                Debug.LogError("[TerritoryManager] Button pair prefab doesn't have enough buttons");
            }
        }
    }

    private void ClearButtonContainer()
    {
        Debug.Log($"[TerritoryManager] Clearing button container (child count: {buttonContainer.childCount})");
        foreach (Transform child in buttonContainer)
        {
            Debug.Log($"[TerritoryManager] Destroying button: {child.gameObject.name}");
            Destroy(child.gameObject);
        }
    }

    private void SelectTerritory(TerritoryData territory)
    {
        Debug.Log($"[TerritoryManager] Selecting territory: {territory.TerritoryName}");
        TerritoryDataHolder.SelectedTerritory = territory;
        Debug.Log($"[TerritoryManager] Stored in TerritoryDataHolder: {TerritoryDataHolder.SelectedTerritory.TerritoryName}");

        StartCoroutine(LoadTerritoryAssets(territory));
    }

    private IEnumerator LoadTerritoryAssets(TerritoryData territory)
    {
        Debug.Log($"[TerritoryManager] Starting asset load for: {territory.TerritoryName}");

        // Пропускаем AR-загрузку в редакторе Unity
#if !UNITY_EDITOR
    string metaPath = Path.Combine(territory.FolderPath, "library_meta.json");
    if (!File.Exists(metaPath))
    {
        Debug.LogError("AR meta data not found!");
        yield break;
    }

    // Загружаем AR библиотеку только на устройстве
    yield return arLibraryLoader.LoadLibraryFromFolder(territory.FolderPath);
    Debug.Log("[TerritoryManager] AR library load completed");
    yield return null; // Даем кадр для завершения
#else
        Debug.Log("[TerritoryManager] Skipping AR load in Unity Editor");
        yield return null; // Корректное продолжение корутины
#endif

        // Общая логика (работает везде)
        if (nextMenu != null)
        {
            Debug.Log("[TerritoryManager] Activating next menu");
            nextMenu.SetActive(true);
        }

        if (territoryInfoManager != null)
        {
            territoryInfoManager.InitializeWithTerritory(territory);
            Debug.Log($"[TerritoryManager] Territory info initialized with {territory.TerritoryName}");
        }
        else
        {
            Debug.LogError("[TerritoryManager] TerritoryInfoManager reference not set!");
        }

        if (currentMenu != null)
        {
            Debug.Log("[TerritoryManager] Deactivating current menu");
            currentMenu.SetActive(false);
        }
    }


    private void DeleteTerritory(GameObject buttonPair, TerritoryData territory)
    {
        Debug.Log($"[TerritoryManager] Attempting to delete territory: {territory.TerritoryName}");
        try
        {
            Debug.Log($"[TerritoryManager] Deleting directory: {territory.FolderPath}");
            Directory.Delete(territory.FolderPath, true);

            _territories.Remove(territory);
            Debug.Log($"[TerritoryManager] Removed from territories list, now contains {_territories.Count} items");

            Destroy(buttonPair);
            Debug.Log("[TerritoryManager] Button pair destroyed");

            ShowStatus("Территория удалена", Color.yellow);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[TerritoryManager] Delete failed: {e.Message}");
            ShowStatus($"Ошибка: {e.Message}", Color.red);
        }
    }

    private void OnAddBuildingClicked()
    {
        Debug.Log("[TerritoryManager] Add Building button clicked");
#if UNITY_EDITOR
        string filePath = UnityEditor.EditorUtility.OpenFilePanel("Выберите ZIP", "", "zip");
        if (!string.IsNullOrEmpty(filePath))
        {
            Debug.Log($"[TerritoryManager] Selected ZIP file: {filePath}");
            StartCoroutine(ProcessNewTerritory(filePath));
        }
#else
        NativeFilePicker.PickFile((path) => {
            if (!string.IsNullOrEmpty(path))
            {
                Debug.Log($"[TerritoryManager] Selected ZIP file: {path}");
                StartCoroutine(ProcessNewTerritory(path));
            }
        }, new[] { "application/zip" });
#endif
    }

    private IEnumerator ProcessNewTerritory(string zipPath)
    {
        Debug.Log($"[TerritoryManager] Processing new territory from: {zipPath}");

        if (!File.Exists(zipPath))
        {
            Debug.LogError($"[TerritoryManager] ZIP file not found: {zipPath}");
            ShowStatus("ZIP файл не найден", Color.red);
            yield break;
        }

        string tempExtractPath = "";
        try
        {
            tempExtractPath = Path.Combine(_territoriesPath, "temp_" + System.Guid.NewGuid().ToString());
            Debug.Log($"[TerritoryManager] Creating temp extraction path: {tempExtractPath}");

            ZipFile.ExtractToDirectory(zipPath, tempExtractPath);
            Debug.Log("[TerritoryManager] ZIP extracted successfully");

            string jsonPath = Path.Combine(tempExtractPath, "points.json");
            if (!File.Exists(jsonPath))
            {
                Debug.LogError($"[TerritoryManager] points.json missing in extracted files");
                ShowStatus("Отсутствует points.json", Color.red);
                yield break;
            }

            Debug.Log($"[TerritoryManager] Loading territory data from: {jsonPath}");
            string jsonContent = File.ReadAllText(jsonPath);
            var territoryData = JsonUtility.FromJson<TerritoryFullData>(jsonContent);

            if (string.IsNullOrEmpty(territoryData.name))
            {
                Debug.LogError("[TerritoryManager] Territory name is empty in JSON");
                ShowStatus("Название территории не указано", Color.red);
                yield break;
            }

            string finalExtractPath = Path.Combine(_territoriesPath, territoryData.name);
            Debug.Log($"[TerritoryManager] Final territory path: {finalExtractPath}");

            if (Directory.Exists(finalExtractPath))
            {
                Debug.Log($"[TerritoryManager] Removing existing directory: {finalExtractPath}");
                Directory.Delete(finalExtractPath, true);
            }

            Debug.Log($"[TerritoryManager] Moving to final location...");
            Directory.Move(tempExtractPath, finalExtractPath);

            // Verify critical files
            string arDataPath = Path.Combine(finalExtractPath, "ar_data.zip");
            Debug.Log($"[TerritoryManager] AR data exists: {File.Exists(arDataPath)}");

            string floorsPath = Path.Combine(finalExtractPath, "floors.json");
            Debug.Log($"[TerritoryManager] Floors data exists: {File.Exists(floorsPath)}");

            Debug.Log("[TerritoryManager] Refreshing territory list...");
            InitializeTerritories();

            ShowStatus($"Территория '{territoryData.name}' добавлена", Color.green);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[TerritoryManager] Territory processing failed: {e}");
            ShowStatus($"Ошибка обработки: {e.Message}", Color.red);

            if (!string.IsNullOrEmpty(tempExtractPath) && Directory.Exists(tempExtractPath))
            {
                try
                {
                    Directory.Delete(tempExtractPath, true);
                    Debug.Log($"[TerritoryManager] Cleaned up temp directory: {tempExtractPath}");
                }
                catch (System.Exception cleanupEx)
                {
                    Debug.LogError($"[TerritoryManager] Temp cleanup failed: {cleanupEx.Message}");
                }
            }
        }
        yield return null;
    }

    private void ShowStatus(string message, Color color)
    {
        Debug.Log($"[TerritoryManager] Status update: {message}");
        if (_statusCoroutine != null)
        {
            Debug.Log("[TerritoryManager] Stopping previous status coroutine");
            StopCoroutine(_statusCoroutine);
        }

        statusText.text = message;
        statusText.color = color;
        _statusCoroutine = StartCoroutine(ClearStatusAfterDelay());
    }

    private IEnumerator ClearStatusAfterDelay()
    {
        Debug.Log($"[TerritoryManager] Status will clear in {statusDisplayTime} seconds");
        yield return new WaitForSeconds(statusDisplayTime);
        statusText.text = "";
        Debug.Log("[TerritoryManager] Status cleared");
    }
}
