#if UNITY_EDITOR
using UnityEditor;
#endif
using System.IO;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;
using System;

public class ARLibraryExporter : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Tools/Prepare AR Library")]
    public static void PrepareLibraryForExport()
    {
        var library = Selection.activeObject as XRReferenceImageLibrary;
        if (library == null)
        {
            Debug.LogError("Select a XRReferenceImageLibrary first!");
            return;
        }

        string tempDir = Path.Combine(Application.dataPath, "../Temp/LibraryExport");
        Directory.CreateDirectory(tempDir);

        var exportData = new LibraryExportData
        {
            imageNames = new string[library.count],
            physicalSizes = new float[library.count]
        };

        for (int i = 0; i < library.count; i++)
        {
            exportData.imageNames[i] = library[i].name;
            exportData.physicalSizes[i] = library[i].width;
        }

        File.WriteAllText(Path.Combine(tempDir, "library_meta.json"), JsonUtility.ToJson(exportData));

        for (int i = 0; i < library.count; i++)
        {
            // Проверка текстуры
            if (library[i].texture == null)
            {
                Debug.LogError($"Texture at index {i} is NULL. Skipping.");
                continue;
            }

            string texPath = AssetDatabase.GetAssetPath(library[i].texture);

            // Проверка пути
            if (string.IsNullOrEmpty(texPath))
            {
                Debug.LogError($"Texture path at index {i} is empty. Check texture import settings.");
                continue;
            }

            // Проверка существования файла
            if (!File.Exists(texPath))
            {
                Debug.LogError($"Texture file not found: {texPath}");
                continue;
            }

            // Копирование
            try
            {
                File.Copy(texPath, Path.Combine(tempDir, $"img_{i}.png"));
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to copy {texPath}: {e.Message}");
            }
        }


        Debug.Log($"Library prepared in: {tempDir}");
        EditorUtility.RevealInFinder(tempDir);
    }
#endif
}

