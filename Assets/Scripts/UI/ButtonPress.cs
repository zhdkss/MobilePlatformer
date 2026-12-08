using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Кнопка немного уменьшается, пока на неё нажимают (работает и на паузе)
public class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    const float Pressed = 0.92f, Speed = 18f;
    Vector3 baseScale;
    float target = 1f, current = 1f;

    void Awake() { baseScale = transform.localScale; }

    public void OnPointerDown(PointerEventData e) { target = Pressed; }
    public void OnPointerUp(PointerEventData e) { target = 1f; }
    public void OnPointerExit(PointerEventData e) { target = 1f; }

    void OnDisable()
    {
        target = current = 1f;
        transform.localScale = baseScale;
    }

    void Update()
    {
        if (Mathf.Approximately(current, target)) return;
        current = Mathf.MoveTowards(current, target, Speed * Time.unscaledDeltaTime);
        transform.localScale = baseScale * current;
    }
}
