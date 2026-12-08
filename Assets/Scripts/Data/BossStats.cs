using UnityEngine;

// Числа баланса босса.
[CreateAssetMenu(menuName = "Gem Runner/Boss Stats")]
public class BossStats : ScriptableObject
{
    public int maxHp = 12;

    [Header("Полёт (восьмёрка)")]
    public float moveSpeed = 0.55f;              // рад/с: один проход через арену ≈ 6 с
    public float moveRange = 6.5f;               // половина ширины полёта
    public float verticalRange = 2.2f;           // насколько поднимается и опускается
    public float hoverHeight = 2.7f;             // центр полёта над точкой появления
    public float enragedSpeedMultiplier = 1.5f;  // вторая фаза летает быстрее

    [Header("Стрельба")]
    public float windUpTime = 0.5f;              // красная вспышка перед выстрелом
    public float fireballSpeed = 5f;
    public float fireballLife = 4f;
    public float shootDelay = 1.8f;              // пауза между выстрелами
    public float enragedShootDelay = 1.2f;       // вторая фаза: ниже половины HP
    public float spreadAngle = 18f;              // угол между шарами в веере
    public int ringCount = 8;                    // шаров в кольце (фаза 2)
}
