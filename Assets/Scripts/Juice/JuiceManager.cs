using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Какие частицы есть в игре. Порядок = порядок presets в JuiceConfig.
public enum Fx { Hit, Death, Pickup, Heart, Dust, Win, BossHit }

// Короткие вызовы из игровых скриптов: Juice.Burst(Fx.Hit, pos), Juice.Shake(true) ...
public static class Juice
{
    public static bool On = true;   // кнопка FX внизу экрана: "до / после" для видео

    public static void Burst(Fx fx, Vector3 pos)
    {
        if (On && JuiceManager.Instance != null) JuiceManager.Instance.Burst(fx, pos);
    }

    public static void Shake(bool strong)
    {
        if (On && JuiceManager.Instance != null) JuiceManager.Instance.Shake(strong);
    }

    public static void HitStop()
    {
        if (On && JuiceManager.Instance != null) JuiceManager.Instance.HitStop();
    }

    public static void Flash(SpriteRenderer sr)
    {
        if (On && JuiceManager.Instance != null) JuiceManager.Instance.Flash(sr);
    }
}

// Один объект на всю игру (DontDestroyOnLoad): частицы, тряска, hit stop,
// вспышка через Shader Graph, пост-обработка и счётчик FPS.
public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance;

    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

    JuiceConfig config;
    ParticleSystem[] systems;
    MaterialPropertyBlock block;

    Transform cam;
    Vector3 shakeOffset;
    float shakeLeft, shakePower;

    bool stopping;

    float fps, fpsTimer;
    int frames;
    GUIStyle labelStyle, buttonStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        JuiceConfig cfg = Resources.Load<JuiceConfig>("JuiceConfig");
        if (cfg == null)
        {
            Debug.LogWarning("No Resources/JuiceConfig. Run Tools > Gem Runner > Juice 1.");
            return;
        }
        GameObject go = new GameObject("JuiceManager");
        DontDestroyOnLoad(go);
        go.AddComponent<JuiceManager>().Init(cfg);
    }

    void Init(JuiceConfig cfg)
    {
        Instance = this;
        config = cfg;
        block = new MaterialPropertyBlock();
        Application.targetFrameRate = config.targetFps;

        systems = new ParticleSystem[config.presets.Length];
        for (int i = 0; i < systems.Length; i++)
            systems[i] = MakeSystem(config.presets[i]);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Hit stop никогда не оставляет игру замороженной
    void OnDisable()
    {
        if (stopping && Time.timeScale == config.hitStopScale) Time.timeScale = 1f;
        stopping = false;
    }

    // ---------- Частицы ----------

    ParticleSystem MakeSystem(FxPreset p)
    {
        GameObject go = new GameObject("Fx_" + p.name);
        go.transform.SetParent(transform, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;                  // система всегда "играет", частицы даём через Emit
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(p.life * 0.6f, p.life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(p.speedMin, p.speedMax);
        main.startSize = new ParticleSystem.MinMaxCurve(p.sizeMin, p.sizeMax);
        main.startColor = new ParticleSystem.MinMaxGradient(p.colorA, p.colorB);
        main.gravityModifier = p.gravity;
        main.maxParticles = 200;

        var emission = ps.emission;
        emission.enabled = false;

        var shape = ps.shape;
        shape.enabled = true;
        if (p.upward)
        {
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.2f;
            shape.rotation = new Vector3(-90f, 0f, 0f);   // конус смотрит вверх по Y
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.1f;
        }

        var size = ps.sizeOverLifetime;      // частицы уменьшаются до нуля
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var color = ps.colorOverLifetime;   // и растворяются в конце
        color.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        color.color = g;

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = config.particleMaterial;
        r.sortingOrder = 50;                // поверх уровня, но под UI

        ps.Play();
        return ps;
    }

    public void Burst(Fx fx, Vector3 pos)
    {
        int i = (int)fx;
        if (i >= systems.Length) return;
        var e = new ParticleSystem.EmitParams { position = new Vector3(pos.x, pos.y, 0f), applyShapeToPosition = true };
        systems[i].Emit(e, config.presets[i].count);
    }

    // ---------- Тряска ----------

    public void Shake(bool strong)
    {
        float power = strong ? config.shakeBig : config.shakeSmall;
        if (shakeLeft > 0f && power < shakePower) return;   // слабая не перебивает сильную
        shakePower = power;
        shakeLeft = config.shakeTime;
    }

    void LateUpdate()
    {
        if (cam != null)
        {
            cam.localPosition -= shakeOffset;
            shakeOffset = Vector3.zero;
            if (shakeLeft > 0f && Time.timeScale > 0f)
            {
                shakeLeft -= Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(shakeLeft / config.shakeTime);
                shakeOffset = (Vector3)(Random.insideUnitCircle * shakePower * k);
                cam.localPosition += shakeOffset;
            }
        }

        frames++;
        fpsTimer += Time.unscaledDeltaTime;
        if (fpsTimer >= 0.5f)
        {
            fps = frames / fpsTimer;
            frames = 0;
            fpsTimer = 0f;
        }
    }

    // ---------- Hit stop ----------

    public void HitStop()
    {
        if (stopping || Time.timeScale == 0f) return;       // на паузе не трогаем время
        StartCoroutine(HitStopRoutine());
    }

    IEnumerator HitStopRoutine()
    {
        stopping = true;
        Time.timeScale = config.hitStopScale;
        yield return new WaitForSecondsRealtime(config.hitStopTime);
        // если за это время нажали паузу, timeScale уже 0 — оставляем паузу
        if (Time.timeScale == config.hitStopScale) Time.timeScale = 1f;
        stopping = false;
    }

    // ---------- Вспышка (Shader Graph) ----------

    public void Flash(SpriteRenderer sr)
    {
        if (sr == null) return;
        if (config.flashMaterial != null && !sr.sharedMaterial.HasProperty(FlashId))
            sr.sharedMaterial = config.flashMaterial;       // один общий материал, без копий

        if (sr.sharedMaterial.HasProperty(FlashId)) StartCoroutine(FlashRoutine(sr));
        else StartCoroutine(TintRoutine(sr));               // запасной вариант без шейдера
    }

    IEnumerator FlashRoutine(SpriteRenderer sr)
    {
        // MaterialPropertyBlock: значение только у этого спрайта, новый материал не создаётся
        for (float t = 0f; t < config.flashTime; t += Time.unscaledDeltaTime)
        {
            if (sr == null) yield break;
            SetFlash(sr, 1f - t / config.flashTime);
            yield return null;
        }
        if (sr != null) SetFlash(sr, 0f);
    }

    void SetFlash(SpriteRenderer sr, float amount)
    {
        sr.GetPropertyBlock(block);
        block.SetFloat(FlashId, amount);
        sr.SetPropertyBlock(block);
    }

    IEnumerator TintRoutine(SpriteRenderer sr)
    {
        Color old = sr.color;
        sr.color = new Color(1f, 0.4f, 0.4f, old.a);
        yield return new WaitForSecondsRealtime(config.flashTime);
        if (sr != null) sr.color = old;
    }

    // ---------- Сцена: камера и пост-обработка ----------

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        shakeOffset = Vector3.zero;
        shakeLeft = 0f;
        if (stopping) { Time.timeScale = 1f; stopping = false; }

        Camera c = Camera.main;
        cam = c != null ? c.transform : null;

        if (config.volumeProfile != null)
        {
            GameObject go = new GameObject("JuiceVolume");
            Volume v = go.AddComponent<Volume>();
            v.isGlobal = true;
            v.priority = 10f;
            v.sharedProfile = config.volumeProfile;
        }
        ApplyOn();
    }

    void ApplyOn()
    {
        Camera c = Camera.main;
        if (c != null) c.GetUniversalAdditionalCameraData().renderPostProcessing = Juice.On;
        foreach (Volume vol in FindObjectsByType<Volume>())
            if (vol.name == "JuiceVolume") vol.enabled = Juice.On;
    }

    // ---------- FPS и кнопка FX ----------

    void OnGUI()
    {
        if (!config.showFps) return;

        int h = Mathf.Max(24, Screen.height / 22);
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            buttonStyle = new GUIStyle(GUI.skin.button);
        }
        labelStyle.fontSize = h / 2;
        buttonStyle.fontSize = h / 2;
        labelStyle.normal.textColor = fps >= 30f ? Color.green : Color.red;

        // снизу по центру, между джойстиком и кнопкой прыжка, внутри safe area
        Rect safe = Screen.safeArea;
        float y = Screen.height - safe.yMin - h * 1.2f;
        float x = Screen.width / 2f;

        GUI.Label(new Rect(x - h * 3.2f, y, h * 3f, h), Mathf.RoundToInt(fps) + " FPS", labelStyle);
        if (!Debug.isDebugBuild) return;   // в релизной сборке остаётся только FPS
        if (GUI.Button(new Rect(x + h * 0.2f, y, h * 3f, h), Loc.Get(Juice.On ? "FX ON" : "FX OFF"), buttonStyle))
        {
            Juice.On = !Juice.On;
            ApplyOn();
        }
    }
}
