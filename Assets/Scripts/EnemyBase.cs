using UnityEngine;

// Общая часть трёх типов врагов: поиск игрока, зрение (дистанция + угол + Raycast),
// мигание перед атакой. Само поведение (состояния) у каждого типа своё.
[RequireComponent(typeof(SpriteRenderer))]
public abstract class EnemyBase : MonoBehaviour
{
    public EnemyStats stats;                        // числа баланса этого типа врага

    [Header("Зрение")]
    public LayerMask obstacleMask;                  // стены и земля закрывают обзор

    [Header("Телеграф атаки")]
    public Color telegraphColor = Color.red;        // цвет мигания перед атакой
    public float flashSpeed = 10f;

    [Header("Спрайт")]
    public bool spriteFacesRight = true;            // куда смотрит картинка без flipX

    [Header("Стены и обрывы")]
    public float bodyHalfWidth = 0.7f;              // полуширина тела (спрайт 1.33)
    public float bodyCenterY = 0.65f;               // высота центра тела над точкой ног
    public float cliffCheckDistance = 1.6f;         // насколько глубоко ищем землю впереди

    protected Transform player;
    protected SpriteRenderer sr;
    protected float stateTimer;                     // сколько секунд мы в текущем состоянии
    protected int facing = -1;                      // -1 влево, 1 вправо
    Color baseColor;

    protected virtual void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        GameObject p = GameObject.FindGameObjectWithTag("Player");  // один раз, не в Update
        if (p != null) player = p.transform;
        Face(facing);
    }

    // Видит ли враг игрока: дистанция, угол и луч без стен на пути
    protected bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector2 toPlayer = player.position - transform.position;
        float dist = toPlayer.magnitude;
        if (dist > stats.viewRange) return false;

        float angle = Vector2.Angle(new Vector2(facing, 0f), toPlayer);
        if (angle > stats.viewAngle * 0.5f) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, toPlayer.normalized, dist, obstacleMask);
        Debug.DrawLine(transform.position, player.position, hit.collider == null ? Color.yellow : Color.gray);
        return hit.collider == null;                // ни во что не упёрлись = видим
    }

    // Враг в кадре? Атаки из-за экрана запрещены
    protected bool IsOnScreen()
    {
        Vector3 v = Camera.main.WorldToViewportPoint(transform.position);
        return v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f;
    }

    // Можно ли сделать шаг длиной step в сторону dir: нет стены перед телом и есть земля под ногами впереди.
    // Враги двигаются через transform, физика их не останавливает, поэтому проверяем сами.
    protected bool CanStep(int dir, float step)
    {
        if (dir == 0) return true;
        Vector2 center = (Vector2)transform.position + Vector2.up * bodyCenterY;
        Vector2 d = new Vector2(dir, 0f);
        float reach = bodyHalfWidth + step + 0.05f;
        if (Physics2D.Raycast(center, d, reach, obstacleMask)) return false;                         // стена на высоте груди
        if (Physics2D.Raycast(center + Vector2.down * 0.5f, d, reach, obstacleMask)) return false;    // и у самых ног
        Vector2 ahead = center + d * (bodyHalfWidth + step);
        return Physics2D.Raycast(ahead, Vector2.down, cliffCheckDistance, obstacleMask);              // обрыв
    }

    protected void Face(int dir)
    {
        if (dir == 0) return;
        facing = dir > 0 ? 1 : -1;
        sr.flipX = spriteFacesRight ? facing < 0 : facing > 0;
    }

    protected void FacePlayer()
    {
        if (player != null) Face(player.position.x > transform.position.x ? 1 : -1);
    }

    protected void Telegraph()
    {
        sr.color = Color.Lerp(baseColor, telegraphColor, Mathf.PingPong(Time.time * flashSpeed, 1f));
    }

    protected void ResetColor() { sr.color = baseColor; }

    protected void PlayWindUpSound()
    {
        GameAudio.Play(Sfx.WindUp);
    }

    void OnDrawGizmosSelected()
    {
        if (stats == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stats.viewRange);
    }
}
