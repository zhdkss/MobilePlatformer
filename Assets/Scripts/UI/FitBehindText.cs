using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Подложка повторяет ширину текста (рекорд на разных языках разной длины)
public class FitBehindText : MonoBehaviour
{
    public TMP_Text text;
    RectTransform rt;

    void Awake() { rt = (RectTransform)transform; }

    void LateUpdate()
    {
        if (text == null) return;
        float w = Mathf.Min(text.preferredWidth, text.rectTransform.rect.width) + 60f;
        if (!Mathf.Approximately(rt.sizeDelta.x, w)) rt.sizeDelta = new Vector2(w, rt.sizeDelta.y);
    }
}
