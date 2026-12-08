using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Босс третьего уровня. Летает над ареной по «восьмёрке» (вверх-вниз и влево-вправо),
// поэтому игроку нужно забираться на платформы, чтобы попасть в него горизонтальной пулей.
// Фаза 1: прицельный огненный шар, каждая третья атака — веер из трёх.
// Фаза 2 (меньше половины HP): летает быстрее, стреляет веером, каждая третья атака — кольцо шаров.
public class Boss : MonoBehaviour
{
    public BossStats stats;
    public Slider hpBar;
    public GameObject fireballPrefab;
    public Transform firePoint;
    public Transform player;

    int hp;
    bool enraged;
    float phase;                 // накопленный угол траектории (скорость меняется без рывков)
    float introTimer;            // первые секунды босс плавно поднимается с земли на траекторию
    Vector3 spawnPos;
    Vector2 center;
    SpriteRenderer sr;

    const float IntroTime = 1.5f;

    void Start()
    {
        spawnPos = transform.position;
        // стартуем в правой точке восьмёрки: sin(π/2) = 1
        phase = Mathf.PI / 2f;
        center = new Vector2(spawnPos.x - stats.moveRange, spawnPos.y + stats.hoverHeight);
        hp = stats.maxHp;
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();
        hpBar.value = 1f;
        firePoint.localPosition = new Vector3(0f, 0.5f, 0f);   // спрайт симметричный: стреляем из центра тела
        StartCoroutine(AttackLoop());
    }

    void Update()
    {
        float speed = enraged ? stats.moveSpeed * stats.enragedSpeedMultiplier : stats.moveSpeed;
        phase += speed * Time.deltaTime;

        // Фигура Лиссажу 1:2 — восьмёрка: по вертикали в два раза чаще, чем по горизонтали
        Vector3 target = new Vector3(
            center.x + Mathf.Sin(phase) * stats.moveRange,
            center.y + Mathf.Sin(phase * 2f) * stats.verticalRange,
            0f);

        if (introTimer < IntroTime)
        {
            introTimer += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, introTimer / IntroTime);
            target = Vector3.Lerp(spawnPos, target, k);
        }
        transform.position = target;
    }

    IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(IntroTime + 0.5f);
        int count = 0;
        while (hp > 0)
        {
            count++;
            sr.color = Color.red;
            GameAudio.Play(Sfx.WindUp);
            yield return new WaitForSeconds(stats.windUpTime);
            sr.color = Color.white;
            if (hp <= 0) yield break;

            if (!enraged)
            {
                if (count % 3 == 0) Spread(3, stats.spreadAngle);
                else Spread(1, 0f);
            }
            else
            {
                if (count % 3 == 0) Ring(stats.ringCount);
                else Spread(3, stats.spreadAngle);
            }

            yield return new WaitForSeconds(enraged ? stats.enragedShootDelay : stats.shootDelay);
        }
    }

    // n шаров веером вокруг направления на игрока
    void Spread(int n, float angleStep)
    {
        Vector2 aim = (player.position - firePoint.position).normalized;
        float start = -angleStep * (n - 1) / 2f;
        for (int i = 0; i < n; i++)
            Fire(Quaternion.Euler(0, 0, start + angleStep * i) * aim, stats.fireballSpeed);
    }

    // кольцо медленных шаров во все стороны
    void Ring(int n)
    {
        float offset = Random.Range(0f, 360f / n);
        for (int i = 0; i < n; i++)
        {
            float a = (offset + 360f / n * i) * Mathf.Deg2Rad;
            Fire(new Vector2(Mathf.Cos(a), Mathf.Sin(a)), stats.fireballSpeed * 0.7f);
        }
    }

    void Fire(Vector2 dir, float speed)
    {
        GameObject ball = Pool.Fire(fireballPrefab, firePoint.position, dir * speed, stats.fireballLife);
        // босс летает над платформами: его шары не разбиваются о тайлы, а пролетают насквозь
        if (ball != null && ball.TryGetComponent(out Hazard h)) h.passThroughGround = true;
    }

    public void TakeHit()
    {
        if (hp <= 0) return;
        hp--;
        GameAudio.Play(Sfx.BossHit);
        Juice.Burst(Fx.BossHit, transform.position);
        Juice.Flash(sr);
        Juice.Shake(true);
        Juice.HitStop();
        hpBar.value = (float)hp / stats.maxHp;

        if (!enraged && hp <= stats.maxHp / 2)
        {
            enraged = true;                              // вторая фаза: сильнее тряска и вспышка
            Juice.Burst(Fx.BossHit, transform.position + Vector3.up * 2f);
            Juice.Shake(true);
        }

        if (hp <= 0)
        {
            StopAllCoroutines();
            if (LevelManager.Instance != null) LevelManager.Instance.Complete();
            else SceneLoader.LoadNext();
        }
    }
}
