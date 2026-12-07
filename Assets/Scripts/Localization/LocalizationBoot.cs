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

        // Правый столбец меню, над кнопкой сброса: не закрывает название и не попадает под баннер внизу
        Transform parent = panel.parent;
        int index = panel.GetSiblingIndex();                          // панели меню рисуются поверх
        MakeButton(parent, menu, "LanguageButton", new Vector2(640f, 130f), null, Loc.Next).SetSiblingIndex(index);
        MakeButton(parent, menu, "PolicyButton", new Vector2(640f, -20f), "PRIVACY POLICY",
            () => Application.OpenURL(AppLinks.PrivacyPolicy)).SetSiblingIndex(index + 1);
    }

    // key == null: кнопка языка (на ней всегда название текущего языка)
    static Transform MakeButton(Transform parent, MainMenuController menu, string name, Vector2 pos, string key, System.Action onClick)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);   // как остальные кнопки меню
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(360f, 120f);
        go.GetComponent<Image>().color = new Color(1f, 0.38f, 0f);

        GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        RectTransform textRt = (RectTransform)textGo.transform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = textRt.offsetMax = Vector2.zero;

        TMP_Text label = textGo.GetComponent<TMP_Text>();
        label.font = menu.bestScoreLabel.font;
        label.fontSize = key == null ? 44f : 26f;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        Loc.Fit(label);
        if (key != null)
        {
            label.textWrappingMode = TextWrappingModes.Normal;            // длинное название политики — в две строки
            label.margin = new Vector4(12f, 6f, 12f, 6f);
            textGo.AddComponent<LocalizedText>().Init(key);
        }
        else label.text = Loc.ButtonName;

        Button button = go.GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            onClick();
            if (key == null) label.text = Loc.ButtonName;
        });
        AudioManager.AddClick(button);
        return go.transform;
    }
}
