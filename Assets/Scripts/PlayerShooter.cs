using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public InputActionReference attackAction;   // Player/Attack
    public GameObject bulletPrefab;
    public Transform firePoint;
    public PlayerStats stats;                   // скорость и время жизни пули

    PlayerController controller;

    void Awake() { controller = GetComponent<PlayerController>(); }

    void OnEnable()
    {
        attackAction.action.Enable();
        attackAction.action.performed += Shoot;
    }

    void OnDisable() { attackAction.action.performed -= Shoot; }

    float nextShotTime;

    // кнопка игрока: не чаще, чем раз в fireCooldown секунд
    void Shoot(InputAction.CallbackContext ctx)
    {
        if (Time.time < nextShotTime) return;
        nextShotTime = Time.time + stats.fireCooldown;
        Fire();
    }

#if UNITY_EDITOR
    // Нагрузочный тест для Profiler: держи F в Play — выстрел каждый кадр
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.isPressed) Fire();
    }
#endif

    void Fire()
    {
        float dir = controller.FacingLeft ? -1f : 1f;
        Pool.Fire(bulletPrefab, firePoint.position, new Vector2(dir * stats.bulletSpeed, 0), stats.bulletLife);
        GameAudio.Play(Sfx.Shoot);
    }
}