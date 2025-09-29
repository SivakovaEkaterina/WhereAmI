using UnityEditor;
using System.IO;
using UnityEngine;
using UnityEngine.XR.ARCore;
using UnityEngine.XR;
using UnityEngine.XR.ARSubsystems;

public class AssetBundleBuilder : MonoBehaviour
{
    // Добавлен новый пункт меню специально для ARCore
    [MenuItem("Tools/Build AssetBundles/Android (ARCore Optimized)")]
    public static void BuildAndroidARCoreOptimized()
    {
        string outputPath = "AssetBundles/Android_ARCore";
        BuildAssetBundlesForPlatformARCore(outputPath, BuildTarget.Android);
    }

    [MenuItem("Tools/Build AssetBundles/Android")]
    public static void BuildAndroidAssetBundles()
    {
        string outputPath = "AssetBundles/Android";
        BuildAssetBundlesForPlatform(outputPath, BuildTarget.Android);
    }

    [MenuItem("Tools/Build AssetBundles/Windows")]
    public static void BuildWindowsAssetBundles()
    {
        string outputPath = "AssetBundles/Windows";
        BuildAssetBundlesForPlatform(outputPath, BuildTarget.StandaloneWindows64);
    }

    [MenuItem("Tools/Build AssetBundles/All Platforms")]
    public static void BuildAllAssetBundles()
    {
        BuildAndroidAssetBundles();
        BuildWindowsAssetBundles();
    }

    // Новая версия метода для ARCore
    // Новая версия метода для ARCore
    private static void BuildAssetBundlesForPlatformARCore(string path, BuildTarget target)
    {
        // Настройки Android под ARCore
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.ARCoreEnabled = true;

#if UNITY_EDITOR
        // Для Unity 2022.3+ используем новый API для обновления библиотек изображений
        try
        {
            // Получаем все ARCore изображения через AssetDatabase
            var guids = AssetDatabase.FindAssets("t:XRReferenceImageLibrary");
            foreach (var guid in guids)
            {
                var pathToLib = AssetDatabase.GUIDToAssetPath(guid);
                var library = AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(pathToLib);
                if (library != null)
                {
                    EditorUtility.SetDirty(library);
                    AssetDatabase.SaveAssetIfDirty(library);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Failed to update ARCore image libraries: {e.Message}");
        }
#endif

        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        BuildPipeline.BuildAssetBundles(
            path,
            BuildAssetBundleOptions.ChunkBasedCompression |
            BuildAssetBundleOptions.StrictMode |
            BuildAssetBundleOptions.ForceRebuildAssetBundle,
            target
        );

        Debug.Log($"ARCore-оптимизированные AssetBundles собраны для {target}\n" +
                 $"Путь: {path}\n" +
                 $"Min SDK: 24, ARM64, ARCore: Enabled");
    }


    // Оригинальный метод без изменений
    private static void BuildAssetBundlesForPlatform(string path, BuildTarget target)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        BuildPipeline.BuildAssetBundles(
            path,
            BuildAssetBundleOptions.None,
            target
        );

        Debug.Log($"AssetBundles успешно собраны для {target} в {path}");
    }
}
