using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.IO;
using System.Collections;

public class ARLibraryLoader : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    private MutableRuntimeReferenceImageLibrary _mutableLibrary;

    public IEnumerator InitializeMutableLibrary()
    {
        // Создаем новую mutable библиотеку
        _mutableLibrary = trackedImageManager.referenceLibrary as MutableRuntimeReferenceImageLibrary;

        if (_mutableLibrary == null)
        {
            Debug.Log("Creating new mutable library at runtime...");

            // Специальный метод для создания mutable библиотеки
            var library = trackedImageManager.CreateRuntimeLibrary() as MutableRuntimeReferenceImageLibrary;

            if (library == null)
            {
                Debug.LogError("Failed to create mutable library");
                yield break;
            }

            // Подменяем библиотеку
            trackedImageManager.referenceLibrary = library;
            _mutableLibrary = library;

            yield return new WaitForEndOfFrame(); // Даем системе инициализироваться
        }
    }

    public IEnumerator LoadLibraryFromFolder(string folderPath)
    {
        yield return InitializeMutableLibrary();

        try
        {
            string metaPath = Path.Combine(folderPath, "library_meta.json");
            Debug.Log($"Loading AR markers from: {folderPath}");

            if (!File.Exists(metaPath))
            {
                Debug.LogError("library_meta.json not found!");
                yield break;
            }

            string metaJson = File.ReadAllText(metaPath);
            LibraryExportData data = JsonUtility.FromJson<LibraryExportData>(metaJson);

            for (int i = 0; i < data.imageNames.Length; i++)
            {
                string imgPath = Path.Combine(folderPath, $"img_{i}.png");
                if (!File.Exists(imgPath))
                {
                    Debug.LogError($"Marker image not found: {imgPath}");
                    continue;
                }

                byte[] imgData = File.ReadAllBytes(imgPath);
                var texture = new Texture2D(2, 2);
                texture.LoadImage(imgData);

                var jobHandle = _mutableLibrary.ScheduleAddImageJob(
                    texture,
                    data.imageNames[i],
                    data.physicalSizes[i]
                );


                Debug.Log($"Added marker: {data.imageNames[i]}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error loading markers: {e.Message}");
        }
    }
}