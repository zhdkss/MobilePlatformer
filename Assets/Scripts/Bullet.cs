using UnityEngine;

public class Bullet : MonoBehaviour
{
    static int groundMask = -1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf) return;      // уже вернулась в пул

        // стена или земля: пуля исчезает (раньше пролетала насквозь)
        if (IsGround(other)) { Pool.Despawn(gameObject); return; }

        Boss boss = other.GetComponent<Boss>();
        if (boss != null)
        {
            boss.TakeHit();
            Pool.Despawn(gameObject);
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            GameAudio.Play(Sfx.Death);
            Juice.Burst(Fx.Death, enemy.transform.position);
            Juice.Shake(false);
            Juice.HitStop();
            Pool.Despawn(enemy.gameObject);
            Pool.Despawn(gameObject);
        }
    }

    // Слой Ground: тайлмап уровня
    public static bool IsGround(Collider2D other)
    {
        if (groundMask < 0) groundMask = LayerMask.GetMask("Ground");
        return (groundMask & (1 << other.gameObject.layer)) != 0;
    }
}
