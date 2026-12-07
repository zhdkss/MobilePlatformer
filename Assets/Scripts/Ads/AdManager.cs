using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_ANDROID && !UNITY_EDITOR
using GoogleMobileAds.Api;
#endif

// Тестовые рекламные блоки Google. Настоящие ID сюда подставлять нельзя до публикации.
public static class AdIds
{
    public const string AndroidAppId = "ca-app-pub-3940256099942544~3347511713";
    public const string Banner = "ca-app-pub-3940256099942544/6300978111";
    public const string Interstitial = "ca-app-pub-3940256099942544/1033173712";
    public const string Rewarded = "ca-app-pub-3940256099942544/5224354917";
}

// Вся реклама игры в одном месте:
//  - баннер только в главном меню;
//  - межстраничная только между уровнями и не чаще раза в 3 минуты;
//  - награда за видео выдаётся только в callback "пользователь досмотрел".
// На телефоне (Android) работает настоящий SDK с тестовыми блоками, в редакторе — имитация.
public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    public const float InterstitialInterval = 180f;   // секунд между межстраничными

    float lastInterstitialTime = -9999f;
    bool mockBusy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        GameObject go = new GameObject("AdManager");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<AdManager>();
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        PlatformInit();
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    static bool IsMenuScene(string name) { return name == "MainMenu"; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsMenuScene(scene.name)) ShowBanner();
        else HideBanner();
    }

    // ---------- публичные вызовы ----------

    public static bool RewardedReady => Instance != null && Instance.IsRewardedReady();

    // onReward вызывается ТОЛЬКО если игрок досмотрел рекламу
    public static void ShowRewarded(Action onReward)
    {
        if (Instance == null) return;
        Instance.PlayRewarded(onReward);
    }

    // Между уровнями: показываем, только если с прошлой межстраничной прошло 3 минуты.
    // next вызывается всегда: после рекламы или сразу.
    public static void ShowInterstitialThen(Action next)
    {
        if (Instance == null || !Instance.TryInterstitial(next)) next();
    }

    bool CooldownPassed()
    {
        return Time.realtimeSinceStartup - lastInterstitialTime >= InterstitialInterval;
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    // ================= Android: настоящий SDK =================

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;

    void PlatformInit()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(status =>
        {
            LoadInterstitial();
            LoadRewarded();
            if (IsMenuScene(SceneManager.GetActiveScene().name)) ShowBanner();
        });
    }

    void ShowBanner()
    {
        if (banner != null) return;
        banner = new BannerView(AdIds.Banner, AdSize.Banner, AdPosition.Bottom);
        banner.LoadAd(new AdRequest());
    }

    void HideBanner()
    {
        if (banner == null) return;
        banner.Destroy();
        banner = null;
    }

    void LoadInterstitial()
    {
        InterstitialAd.Load(AdIds.Interstitial, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) { Debug.Log("Interstitial failed: " + error); return; }
            interstitial = ad;
        });
    }

    void LoadRewarded()
    {
        RewardedAd.Load(AdIds.Rewarded, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null) { Debug.Log("Rewarded failed: " + error); return; }
            rewarded = ad;
        });
    }

    bool IsRewardedReady() { return rewarded != null && rewarded.CanShowAd(); }

    void PlayRewarded(Action onReward)
    {
        if (!IsRewardedReady()) return;
        RewardedAd ad = rewarded;
        rewarded = null;
        ad.OnAdFullScreenContentClosed += LoadRewarded;       // следующая реклама грузится заранее
        ad.OnAdFullScreenContentFailed += error => LoadRewarded();
        ad.Show(reward => onReward());                         // callback награды
    }

    bool TryInterstitial(Action next)
    {
        if (interstitial == null || !interstitial.CanShowAd() || !CooldownPassed()) return false;
        InterstitialAd ad = interstitial;
        interstitial = null;
        lastInterstitialTime = Time.realtimeSinceStartup;
        ad.OnAdFullScreenContentClosed += () => { LoadInterstitial(); next(); };
        ad.OnAdFullScreenContentFailed += error => { LoadInterstitial(); next(); };
        ad.Show();
        return true;
    }

#else
    // ================= Редактор и другие платформы: имитация =================

    bool mockBanner;

    void PlatformInit() { }
    void ShowBanner() { mockBanner = true; }
    void HideBanner() { mockBanner = false; }
    bool IsRewardedReady() { return !mockBusy; }

    void PlayRewarded(Action onReward)
    {
        if (mockBusy) return;
        StartCoroutine(MockAd("REWARDED", 2f, onReward));
    }

    bool TryInterstitial(Action next)
    {
        if (mockBusy || !CooldownPassed()) return false;
        lastInterstitialTime = Time.realtimeSinceStartup;
        StartCoroutine(MockAd("INTERSTITIAL", 1f, next));
        return true;
    }

    IEnumerator MockAd(string title, float seconds, Action done)
    {
        mockBusy = true;
        mockTitle = title;
        yield return new WaitForSecondsRealtime(seconds);
        mockBusy = false;
        mockTitle = null;
        done();
    }

    string mockTitle;

    void OnGUI()
    {
        int h = Mathf.Max(40, Mathf.RoundToInt(Screen.height * 0.12f));   // как настоящий баннер 50dp в горизонтальном режиме
        if (mockBanner) GUI.Box(new Rect(0, Screen.height - h, Screen.width, h), "TEST BANNER (editor mock)");
        if (mockTitle != null) GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "TEST " + mockTitle + " AD (editor mock)");
    }
#endif
}
