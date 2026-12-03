using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Boss boss = other.GetComponent<Boss>();
        if (boss != null)
        {
            boss.TakeHit();
            Destroy(gameObject);
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null){
            GameAudio.Play(Sfx.Death);
            Juice.Burst(Fx.Death, enemy.transform.position);
            Juice.Shake(false);
            Juice.HitStop();
            Destroy(enemy.gameObject);
            Destroy(gameObject);

        }
    }
}