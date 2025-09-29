using UnityEngine;
using System;
using UnityEditor;
using System.Collections;

public class FileImporter : MonoBehaviour
{
    public event Action<string, bool> OnImportComplete;

    public string ImportFile()
    {
#if UNITY_EDITOR
        string path = EditorUtility.OpenFilePanel("Выберите ZIP архив", "", "zip");
        OnImportComplete?.Invoke(path, !string.IsNullOrEmpty(path));
        return path; // Возвращаем путь к файлу
#elif UNITY_ANDROID
        StartCoroutine(AndroidImportRoutine());
        return "temp_path"; // Возвращаем временный путь для Android
#else
        OnImportComplete?.Invoke(null, false);
        return null; // Возвращаем null для других платформ
#endif
    }

#if UNITY_ANDROID
    private IEnumerator AndroidImportRoutine()
    {
        // Реализация для Android
        yield return null;
        OnImportComplete?.Invoke("temp_path", true);
    }
#endif
}
