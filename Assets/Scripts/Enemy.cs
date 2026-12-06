using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyStats stats;      // урон от касания и сила отскока

    [Header("Ходьба")]
    public float patrolHalfWidth = 2.5f;   // ходит на столько влево и вправо от места, где стоит в сцене
    public float patrolSpeed = 1.5f;
    public float bodyHalfWidth = 0.7f;
    public float bodyCenterY = 0.65f;

    float startX, targetX;
    int dir = 1;
    LayerMask ground;

    void Awake()
    {
        // Старая анимация двигала врага по фиксированным координатам и не знала про стены: ходим скриптом
        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.enabled = false;
        ground = LayerMask.GetMask("Ground");
        startX = transform.position.x;
    }

    void Update()
    {
        float step = patrolSpeed * Time.deltaTime;
        float x = transform.position.x;
        if (x + dir * step > startX + patrolHalfWidth || x + dir * step < startX - patrolHalfWidth || Blocked(step)) dir = -dir;
        else transform.position += new Vector3(dir * step, 0f, 0f);
    }

    // стена впереди (грудь и ноги) или обрыв под ногами
    bool Blocked(float step)
    {
        Vector2 center = (Vector2)transform.position + Vector2.up * bodyCenterY;
        Vector2 d = new Vector2(dir, 0f);
        float reach = bodyHalfWidth + step + 0.05f;
        if (Physics2D.Raycast(center, d, reach, ground)) return true;
        if (Physics2D.Raycast(center + Vector2.down * 0.5f, d, reach, ground)) return true;
        return !Physics2D.Raycast(center + d * (bodyHalfWidth + step), Vector2.down, 1.6f, ground);
    }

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