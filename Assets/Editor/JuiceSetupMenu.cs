using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Tools > Gem Runner > Juice 1: создаёт всё, что нужно JuiceManager.
// Можно запускать много раз: существующие ассеты обновляются, а не дублируются.
public static class JuiceSetupMenu
{
    const string Folder = "Assets/Juice";
    const string ParticleMatPath = Folder + "/ParticleMat.mat";
    const string ProfilePath = Folder + "/JuiceVolumeProfile.asset";
    const string ConfigPath = "Assets/Resources/JuiceConfig.asset";

    [MenuItem("Tools/Gem Runner/Juice 1 - Create or Update JuiceConfig")]
    static void CreateConfig()
    {
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "Juice");
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");

        Material particleMat = MakeParticleMaterial();
        VolumeProfile profile = MakeProfile();

        JuiceConfig config = AssetDatabase.LoadAssetAtPath<JuiceConfig>(ConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<JuiceConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
        }
        config.particleMaterial = particleMat;
        config.volumeProfile = profile;
        config.flashMaterial = FindFlashMaterial();
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();

        if (config.flashMaterial == null)
            Debug.LogWarning("JuiceConfig ready, but no flash material yet. Make the HitFlash Shader Graph and a material named HitFlashMat, then run Juice 1 again.");
        else
            Debug.Log("JuiceConfig ready with flash material " + config.flashMaterial.name + ": " + ConfigPath);
        Selection.activeObject = config;
    }

    static Material MakeParticleMaterial()
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ParticleMatPath);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, ParticleMatPath);
        return mat;
    }

    static VolumeProfile MakeProfile()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, ProfilePath);
        }

        // Мягкие значения: эффекты не должны прятать врагов и кнопки
        Bloom bloom = Get<Bloom>(profile);
        bloom.threshold.Override(0.9f);
        bloom.intensity.Override(0.6f);
        bloom.scatter.Override(0.6f);

        ColorAdjustments color = Get<ColorAdjustments>(profile);
        color.contrast.Override(10f);
        color.saturation.Override(15f);

        Vignette vignette = Get<Vignette>(profile);
        vignette.intensity.Override(0.25f);
        vignette.smoothness.Override(0.4f);

        EditorUtility.SetDirty(profile);
        return profile;
    }

    // Компоненты профиля хранятся внутри самого ассета, как это делает Unity
    static T Get<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet(out T existing)) return existing;
        T c = profile.Add<T>(true);
        c.name = typeof(T).Name;
        c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(c, profile);
        return c;
    }

    static Material FindFlashMaterial()
    {
        foreach (string guid in AssetDatabase.FindAssets("HitFlashMat t:Material"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path) == "HitFlashMat")
                return AssetDatabase.LoadAssetAtPath<Material>(path);
        }
        return null;
    }
}
