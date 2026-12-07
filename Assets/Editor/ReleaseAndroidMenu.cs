using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Tools > Gem Runner > Release 3: настройки Android-сборки для Google Play.
// Пароли и сам keystore сюда не попадают: их вводит человек в Project Settings > Player > Publishing Settings.
public static class ReleaseAndroidMenu
{
    [MenuItem("Tools/Gem Runner/Release 3 - Android Release Settings")]
    static void Apply()
    {
        PlayerSettings.productName = "Gem Runner";                       // не длиннее 30 знаков для магазина
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.diasabris.gemrunner");

        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.bundleVersionCode = Mathf.Max(PlayerSettings.Android.bundleVersionCode, 1);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        EditorUserBuildSettings.buildAppBundle = true;                   // .aab для Google Play

        SetAdMobTestAppId();
        AssetDatabase.SaveAssets();
        Debug.Log("Android release settings done: IL2CPP, ARM64, AAB, version " + PlayerSettings.bundleVersion +
                  " (code " + PlayerSettings.Android.bundleVersionCode + "). Next: create the keystore in Publishing Settings.");
    }

    // Тестовый App ID Google: настоящий нельзя до публикации
    static void SetAdMobTestAppId()
    {
        Type type = Type.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings, GoogleMobileAds.Editor");
        if (type == null) { Debug.LogWarning("AdMob package is not installed yet. Wait for Package Manager, then run this menu again."); return; }

        MethodInfo load = type.GetMethod("LoadInstance", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        object settings = load.Invoke(null, null);
        type.GetProperty("GoogleMobileAdsAndroidAppId").SetValue(settings, AdIds.AndroidAppId);
        EditorUtility.SetDirty((UnityEngine.Object)settings);
        AssetDatabase.SaveAssets();                                     // иначе после перезапуска Unity ID пропадает
        Debug.Log("AdMob Android App ID set to the Google TEST id.");
    }
}
