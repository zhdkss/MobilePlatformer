using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Панель плавно появляется за 0.15 с (на реальном времени, поэтому работает и в паузе)
[RequireComponent(typeof(RectTransform))]
public class PanelFade : MonoBehaviour
{
    const float Duration = 0.15f;
    CanvasGroup group;
    float t;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        t = 0f;
        if (group != null) group.alpha = 0f;
    }

    void Update()
    {
        if (t >= Duration) return;
        t += Time.unscaledDeltaTime;
        group.alpha = Mathf.Clamp01(t / Duration);
    }
}
