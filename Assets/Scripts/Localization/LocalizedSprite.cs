using UnityEngine;
using UnityEngine.UI;

// Картинка со словом внутри (FIRE, JUMP): английская остаётся оригиналом,
// казахская и русская лежат в Resources/ButtonSprites и подставляются при смене языка.
public class LocalizedSprite : MonoBehaviour
{
    Image image;
    Sprite original;
    string baseName;

    public void Init(string spriteBase)
    {
        baseName = spriteBase;
        image = GetComponent<Image>();
        original = image.sprite;
        Loc.Changed += Apply;
        Apply();
    }

    void OnDestroy()
    {
        Loc.Changed -= Apply;
    }

    void Apply()
    {
        Sprite sprite = Loc.Current == Lang.English ? null : Resources.Load<Sprite>("ButtonSprites/" + baseName + "_" + Loc.Code);
        image.sprite = sprite != null ? sprite : original;
    }
}
