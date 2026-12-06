using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Работает сам во всех сценах (в сценах ничего настраивать не надо):
// 1) находит надписи, текст которых есть в таблице Loc, и делает их переводимыми;
// 2) в главном меню добавляет кнопку языка в правый верхний угол.
public static class LocalizationBoot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // вместе со скрытыми панелями: пауза, выбор уровня, подтверждение
        foreach (TMP_Text label in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (!Loc.Has(label.text) || label.GetComponent<LocalizedText>() != null) continue;
            label.gameObject.AddComponent<LocalizedText>().Init(label.text);
        }

        // кнопки прыжка и огня: слово нарисовано прямо в картинке, поэтому у них свои картинки на каждый язык
        foreach (Image image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include))
        {
            if (image.sprite == null || image.GetComponent<LocalizedSprite>() != null) continue;
            string n = image.sprite.name;
            if (n.StartsWith("btn_fire")) image.gameObject.AddComponent<LocalizedSprite>().Init("btn_fire");
            else if (n.StartsWith("btn_jump")) image.gameObject.AddComponent<LocalizedSprite>().Init("btn_jump");
        }

        PauseMenu pause = Object.FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);
        if (pause != null) RewardedHeartButton.Add(pause);

        MainMenuController menu = Object.FindAnyObjectByType<MainMenuController>();
        if (menu != null) AddLanguageButton(menu);
    }

    static void AddLanguageButton(MainMenuController menu)
    {
        Transform panel = menu.levelSelectPanel.transform;

        // слой на весь экран с SafeArea, чтобы кнопка не попала под "чёлку"
        GameObject area = new GameObject("LanguageArea", typeof(RectTransform), typeof(SafeArea));
        area.transform.SetParent(panel.parent, false);
        area.transform.SetSiblingIndex(panel.GetSiblingIndex());     // панели меню рисуются поверх

        MakeButton(area.transform, menu, "LanguageButton", new Vector2(-40f, -40f), null, Loc.Next);
        MakeButton(area.transform, menu, "PolicyButton", new Vector2(-40f, -180f), "PRIVACY POLICY",
            () => Application.OpenURL(AppLinks.PrivacyPolicy));
    }

    // key == null: кнопка языка (на ней всегда название текущего языка)
    static void MakeButton(Transform parent, MainMenuController menu, string name, Vector2 pos, string key, System.Action onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = key == null ? new Vector2(240f, 120f) : new Vector2(420f, 100f);
        go.GetComponent<Image>().color = new Color(1f, 0.38f, 0f);

        GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        RectTransform textRt = (RectTransform)textGo.transform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = textRt.offsetMax = Vector2.zero;

        TMP_Text label = textGo.GetComponent<TMP_Text>();
        label.font = menu.bestScoreLabel.font;
        label.fontSize = key == null ? 44f : 30f;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        Loc.Fit(label);
        if (key != null) textGo.AddComponent<LocalizedText>().Init(key);
        else label.text = Loc.ButtonName;

        Button button = go.GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            onClick();
            if (key == null) label.text = Loc.ButtonName;
        });
        AudioManager.AddClick(button);
    }
}
