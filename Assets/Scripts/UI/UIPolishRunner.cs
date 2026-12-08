using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIPolishRunner : MonoBehaviour
{
    void Start()
    {
        UIPolish.Apply();
        Destroy(gameObject);
    }
}
