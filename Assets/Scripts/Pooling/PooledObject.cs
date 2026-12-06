using UnityEngine;
using UnityEngine.Pool;

// Добавляется пулом на каждый созданный объект: помнит свой пул и отсчитывает время жизни
// (замена Destroy(obj, life)).
public class PooledObject : MonoBehaviour
{
    ObjectPool<PooledObject> pool;
    float timeLeft;

    public Rigidbody2D Body { get; private set; }   // берём один раз, без GetComponent на выстрел

    public void Init(ObjectPool<PooledObject> owner)
    {
        pool = owner;
        Body = GetComponent<Rigidbody2D>();
    }

    // 0 = живёт, пока его не вернут
    public void SetLife(float seconds)
    {
        timeLeft = seconds;
    }

    public void Release()
    {
        timeLeft = 0f;
        pool.Release(this);
    }

    void Update()
    {
        if (timeLeft <= 0f) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Release();
    }
}
