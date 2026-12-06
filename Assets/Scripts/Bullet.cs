using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf) return;      // уже вернулась в пул

        Boss boss = other.GetComponent<Boss>();
        if (boss != null)
        {
            boss.TakeHit();
            Pool.Despawn(gameObject);
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null){
            GameAudio.Play(Sfx.Death);
            Juice.Burst(Fx.Death, enemy.transform.position);
            Juice.Shake(false);
            Juice.HitStop();
            Pool.Despawn(enemy.gameObject);
            Pool.Despawn(gameObject);

        }
    }
}