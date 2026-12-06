using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Boss : MonoBehaviour
{
    public BossStats stats;            // числа баланса босса
    public Slider hpBar;
    public GameObject fireballPrefab;
    public Transform firePoint;
    public Transform player;

    int hp;
    float startX;

    SpriteRenderer sr;

    void Start()
    {
        startX = transform.position.x;
        hp = stats.maxHp;
        sr = GetComponent<SpriteRenderer>();
        hpBar.value = 1f;
        StartCoroutine(AttackLoop());
    }
    
    void Update()
    {
        // босс ходит влево-вправо вокруг стартовой точки
        float x = startX + Mathf.Sin(Time.time * stats.moveSpeed) * stats.moveRange;
        // стены арены и защитная стена: босс упирается в них, а не проходит насквозь
        float dx = x - transform.position.x;
        if (Mathf.Abs(dx) > 0.0001f)
        {
            Vector2 dir = new Vector2(Mathf.Sign(dx), 0f);
            Vector2 center = (Vector2)transform.position + Vector2.up * 0.5f;
            int ground = LayerMask.GetMask("Ground");
            if (Physics2D.Raycast(center, dir, bodyHalfWidth + Mathf.Abs(dx), ground)) return;
        }
        transform.position = new Vector3(x, transform.position.y, 0);
    }

    public float bodyHalfWidth = 1.2f;   // полуширина босса для проверки стен

    IEnumerator AttackLoop()
    {
        while (hp > 0)
        {
            // Вторая фаза: ниже половины HP стреляет чаще
            float delay = hp > stats.maxHp / 2 ? stats.shootDelay : stats.enragedShootDelay;
            sr.color = Color.red;
            GameAudio.Play(Sfx.WindUp);              // предупреждение перед выстрелом
            yield return new WaitForSeconds(stats.windUpTime);
            sr.color = Color.white;
            Shoot();
            yield return new WaitForSeconds(delay);
        }
    }

    void Shoot()
    {
        Vector2 dir = (player.position - firePoint.position).normalized;
        Pool.Fire(fireballPrefab, firePoint.position, dir * stats.fireballSpeed, stats.fireballLife);
    }

    public void TakeHit()
    {
        hp--;
        GameAudio.Play(Sfx.BossHit);
        Juice.Burst(Fx.BossHit, transform.position);
        Juice.Flash(sr != null ? sr : GetComponentInChildren<SpriteRenderer>());
        Juice.Shake(true);
        Juice.HitStop();
        hpBar.value = (float)hp / stats.maxHp;
        if (hp <= 0)
        {
            // победа над боссом = уровень пройден: рекорд и сохранение в LevelManager
            if (LevelManager.Instance != null) LevelManager.Instance.Complete();
            else SceneLoader.LoadNext();
        }

    }

}