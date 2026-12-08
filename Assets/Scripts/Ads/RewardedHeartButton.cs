using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Кнопка в меню паузы: "Смотри рекламу — получи сердце".
// Сердце даётся только в callback награды, а не при нажатии.
public class RewardedHeartButton : MonoBehaviour
{
    Button button;

    public static void Add(PauseMenu pause)
    {
        Transform panel = pause.pausePanel.transform;
        AddDim(panel);

        // Четыре кнопки столбиком от центра с одинаковым шагом: раньше кнопка рекламы
        // стояла внизу маленькой панели и перекрывала "Начать заново" и "В меню".
        float y = 225f;
        foreach (string name in new[] { "ResumeButton", "RestartButton", "MenuButton" })
        {
            RectTransform item = panel.Find(name) as RectTransform;
            if (item == null) continue;
            item.anchorMin = item.anchorMax = new Vector2(0.5f, 0.5f);
            item.anchoredPosition = new Vector2(0f, y);
            item.sizeDelta = new Vector2(500f, 120f);
            y -= 150f;
        }

        GameObject go = new GameObject("WatchAdButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(RewardedHeartButton));
        go.transform.SetParent(panel, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(780f, 120f);
        go.GetComponent<Image>().color = new Color(0.2f, 0.6f, 0.9f);

        GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        RectTransform textRt = (RectTransform)textGo.transform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = textRt.offsetMax = Vector2.zero;

        TMP_Text label = textGo.GetComponent<TMP_Text>();
        TMP_Text sample = pause.pausePanel.GetComponentInChildren<TMP_Text>(true);
        if (sample != null) label.font = sample.font;
        label.fontSize = 40f;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        Loc.Fit(label);
        textGo.AddComponent<LocalizedText>().Init("WATCH AD: +1 HEART");

        Button b = go.GetComponent<Button>();
        b.onClick.AddListener(() => AdManager.ShowRewarded(GiveHeart));
        AudioManager.AddClick(b);
    }

    // Полупрозрачное затемнение за кнопками паузы: игра видна, но не мешает читать кнопки
    static void AddDim(Transform panel)
    {
        GameObject dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
        dim.transform.SetParent(panel, false);
        dim.transform.SetAsFirstSibling();                 // под кнопками
        RectTransform rt = (RectTransform)dim.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(10000f, 10000f);         // шире любого экрана
        dim.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
        panel.SetAsLastSibling();                           // панель поверх HUD и джойстика
    }

    void Awake() { button = GetComponent<Button>(); }

    // серая, пока реклама не загрузилась
    void Update() { button.interactable = AdManager.RewardedReady; }

    static void GiveHeart()
    {
        PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
        if (player != null) player.Heal(1);
    }
}
