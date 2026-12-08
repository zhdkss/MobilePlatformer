using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Лёгкая полировка интерфейса во всех сценах, без правки самих сцен:
//  - тёмная подложка под ползунками громкости и рекордом в главном меню (читаются на любом фоне);
//  - обводка у надписей HUD (таймер, камни, счёт), чтобы их было видно на светлом небе;
//  - кнопки чуть "проседают" при нажатии;
//  - панели (выбор уровня, подтверждение, пауза) плавно появляются.
public static class UIPolish
{
    static readonly Color Backing = new Color(0.08f, 0.11f, 0.16f, 0.72f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Ждём Start: к этому моменту другие скрипты уже добавили свои кнопки (язык, политика, реклама)
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        new GameObject("UIPolish").AddComponent<UIPolishRunner>();
    }

    public static void Apply()
    {
        MainMenuController menu = Object.FindAnyObjectByType<MainMenuController>();
        if (menu != null) PolishMenu(menu);
        else OutlineHud();

        foreach (Button b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
            if (b.GetComponent<ButtonPress>() == null) b.gameObject.AddComponent<ButtonPress>();

        PauseMenu pause = Object.FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);
        if (pause != null && pause.pausePanel != null) AddFade(pause.pausePanel);
    }

    static void PolishMenu(MainMenuController menu)
    {
        AddFade(menu.levelSelectPanel);
        AddFade(menu.confirmPanel);

        // подложка под блоком громкости: подписи + ползунки
        var parts = new List<RectTransform>();
        if (menu.musicSlider) parts.Add((RectTransform)menu.musicSlider.transform);
        if (menu.sfxSlider) parts.Add((RectTransform)menu.sfxSlider.transform);
        if (parts.Count > 0)
        {
            Transform parent = parts[0].parent;
            foreach (string n in new[] { "MusicLabel", "SfxLabel" })
            {
                Transform t = parent.Find(n);
                if (t != null)
                {
                    parts.Add((RectTransform)t);
                    TMP_Text label = t.GetComponent<TMP_Text>();
                    if (label != null) label.color = Color.white;
                }
            }
            MakeBacking(parent, parts, new Vector2(40f, 24f), "VolumeBacking");
        }

        // подложка под рекордом подстраивается под ширину текста
        if (menu.bestScoreLabel != null)
        {
            menu.bestScoreLabel.color = Color.white;
            RectTransform rt = MakeBacking(menu.bestScoreLabel.transform.parent,
                new List<RectTransform> { menu.bestScoreLabel.rectTransform }, new Vector2(0f, 6f), "ScoreBacking");
            rt.gameObject.AddComponent<FitBehindText>().text = menu.bestScoreLabel;
        }
    }

    // Тёмный прямоугольник за группой элементов (под ними по порядку отрисовки)
    static RectTransform MakeBacking(Transform parent, List<RectTransform> parts, Vector2 padding, string name)
    {
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
        int first = int.MaxValue;
        foreach (RectTransform r in parts)
        {
            Vector2 c = r.anchoredPosition, half = r.sizeDelta * 0.5f;    // у этих элементов якорь и пивот в центре
            min = Vector2.Min(min, c - half);
            max = Vector2.Max(max, c + half);
            first = Mathf.Min(first, r.GetSiblingIndex());
        }

        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.transform.SetSiblingIndex(first);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = (min + max) * 0.5f;
        rt.sizeDelta = max - min + padding * 2f;
        Image img = go.GetComponent<Image>();
        img.color = Backing;
        img.raycastTarget = false;
        return rt;
    }

    // Белые надписи в уровне получают тёмную обводку (кнопки не трогаем)
    static void OutlineHud()
    {
        foreach (TMP_Text t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (t.GetComponentInParent<Button>(true) != null) continue;
            t.outlineWidth = 0.18f;
            t.outlineColor = new Color32(31, 42, 55, 255);
        }
    }

    static void AddFade(GameObject panel)
    {
        if (panel != null && panel.GetComponent<PanelFade>() == null) panel.AddComponent<PanelFade>();
    }
}
