using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyStats stats;      // урон от касания и сила отскока

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf || !other.CompareTag("Player")) return;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();

        // игрок падает сверху -> враг умирает
        if (playerRb.linearVelocity.y < 0 && other.transform.position.y > transform.position.y)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, stats.stompBounce);
            GameAudio.Play(Sfx.Death);
            Juice.Burst(Fx.Death, transform.position);
            Juice.Shake(false);
            Juice.HitStop();
            Pool.Despawn(gameObject);
        }
        else
        {
            other.GetComponent<PlayerHealth>().TakeDamage(stats.contactDamage);
        }
    }
}