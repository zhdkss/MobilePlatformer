using System;
using UnityEngine;
using UnityEngine.Rendering;

// Все настройки эффектов в одном ассете: Assets/Resources/JuiceConfig.asset.
// JuiceManager находит его сам, поэтому в сценах ничего настраивать не надо.
[CreateAssetMenu(menuName = "Gem Runner/Juice Config")]
public class JuiceConfig : ScriptableObject
{
    [Header("Материалы")]
    public Material particleMaterial;     // простой спрайтовый материал для частиц
    public Material flashMaterial;        // материал из Shader Graph HitFlash (_FlashAmount)
    public VolumeProfile volumeProfile;   // bloom, color adjustments, vignette

    [Header("Вспышка")]
    public float flashTime = 0.12f;

    [Header("Тряска камеры")]
    public float shakeSmall = 0.08f;      // убили врага
    public float shakeBig = 0.22f;        // урон игроку, удар по боссу
    public float shakeTime = 0.18f;

    [Header("Hit stop")]
    public float hitStopTime = 0.05f;
    public float hitStopScale = 0.02f;    // почти стоп, но не 0, чтобы не путать с паузой

    [Header("Телефон")]
    public int targetFps = 60;            // iOS по умолчанию держит 30
    public bool showFps = true;

    // Порядок совпадает с enum Fx
    public FxPreset[] presets =
    {
        new FxPreset("Hit",     new Color(1f, .25f, .2f),  new Color(1f, .8f, .3f),  14, 2f, 5f, .08f, .16f, .35f, .5f,  false),
        new FxPreset("Death",   new Color(1f, .55f, .1f),  new Color(.35f, .3f, .3f), 22, 2f, 6f, .10f, .22f, .55f, 1f,   false),
        new FxPreset("Pickup",  new Color(1f, .9f, .25f),  new Color(.4f, 1f, .9f),  12, 1.5f, 3.5f, .06f, .12f, .45f, -.2f, false),
        new FxPreset("Heart",   new Color(1f, .3f, .45f),  new Color(1f, .7f, .8f),  12, 1.5f, 3.5f, .06f, .12f, .45f, -.2f, false),
        new FxPreset("Dust",    new Color(.85f, .8f, .7f), new Color(.6f, .55f, .5f), 8, .8f, 2f, .08f, .16f, .35f, .1f,  true),
        new FxPreset("Win",     new Color(1f, .8f, .2f),   new Color(.3f, .8f, 1f),  40, 3f, 7f, .08f, .16f, 1f,   .8f,  true),
        new FxPreset("BossHit", new Color(1f, 1f, 1f),     new Color(1f, .45f, .1f), 18, 2.5f, 6f, .08f, .18f, .4f, .4f,  false),
    };
}

[Serializable]
public class FxPreset
{
    public string name;
    public Color colorA = Color.white;
    public Color colorB = Color.white;
    public int count = 10;
    public float speedMin = 1f, speedMax = 3f;
    public float sizeMin = .1f, sizeMax = .2f;
    public float life = .5f;
    public float gravity = 0f;
    public bool upward;                   // конус вверх (пыль, конфетти) или круг во все стороны

    public FxPreset(string name, Color a, Color b, int count, float speedMin, float speedMax,
                    float sizeMin, float sizeMax, float life, float gravity, bool upward)
    {
        this.name = name; colorA = a; colorB = b; this.count = count;
        this.speedMin = speedMin; this.speedMax = speedMax;
        this.sizeMin = sizeMin; this.sizeMax = sizeMax;
        this.life = life; this.gravity = gravity; this.upward = upward;
    }
}
