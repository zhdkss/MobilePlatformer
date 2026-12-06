using TMPro;
using UnityEngine;

// Постоянная надпись интерфейса: помнит ключ и переписывает себя при смене языка.
public class LocalizedText : MonoBehaviour
{
    public string key;

    TMP_Text label;

    public void Init(string textKey)
    {
        key = textKey;
        label = GetComponent<TMP_Text>();
        Loc.Fit(label);
        Loc.Changed += Apply;
        Apply();
    }

    void OnDestroy()
    {
        Loc.Changed -= Apply;
    }

    void Apply()
    {
        label.text = Loc.Get(key);
    }
}
