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
        GameObject go = new GameObject("WatchAdButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(RewardedHeartButton));
        go.transform.SetParent(pause.pausePanel.transform, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.12f);
        rt.sizeDelta = new Vector2(820f, 120f);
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

    void Awake() { button = GetComponent<Button>(); }

    // серая, пока реклама не загрузилась
    void Update() { button.interactable = AdManager.RewardedReady; }

    static void GiveHeart()
    {
        PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
        if (player != null) player.Heal(1);
    }
}
