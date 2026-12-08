using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

// Object pooling: пули и огненные шары не создаются и не уничтожаются на каждый выстрел,
// а выключаются и используются снова (UnityEngine.Pool.ObjectPool, по пулу на префаб).
// Частицы переиспользуются отдельно: JuiceManager держит по одной системе на эффект и вызывает Emit.
public static class Pool
{
    public const string EditorKey = "GemRunner.Pooling";

    // В редакторе пул можно выключить (Tools > Gem Runner > Release 1),
    // чтобы снять в Profiler GC Alloc "до". В сборке всегда включён.
    public static bool Enabled = true;

    static readonly Dictionary<GameObject, ObjectPool<PooledObject>> pools =
        new Dictionary<GameObject, ObjectPool<PooledObject>>();

    // Эти имена видно в Profiler > CPU Usage > Hierarchy
    static readonly ProfilerMarker FireMarker = new ProfilerMarker("GemRunner.Fire");
    static readonly ProfilerMarker DespawnMarker = new ProfilerMarker("GemRunner.Despawn");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
#if UNITY_EDITOR
        Enabled = UnityEditor.EditorPrefs.GetBool(EditorKey, true);
#endif
        pools.Clear();
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    // Объекты пула живут в сцене и исчезают вместе с ней
    static void OnSceneUnloaded(Scene scene)
    {
        pools.Clear();
    }

    // Выстрел: позиция, скорость, время жизни
    public static GameObject Fire(GameObject prefab, Vector3 position, Vector2 velocity, float life)
    {
        using (FireMarker.Auto())
        {
            if (!Enabled)
            {
                GameObject go = Object.Instantiate(prefab, position, Quaternion.identity);
                go.GetComponent<Rigidbody2D>().linearVelocity = velocity;
                Object.Destroy(go, life);
                return go;
            }

            PooledObject item = Take(prefab, position);
            item.SetLife(life);
            if (item.Body != null) item.Body.linearVelocity = velocity;
            return item.gameObject;
        }
    }

    // Объект без времени жизни (враги из LevelData)
    public static GameObject Spawn(GameObject prefab, Vector3 position)
    {
        if (!Enabled) return Object.Instantiate(prefab, position, Quaternion.identity);
        return Take(prefab, position).gameObject;
    }

    // Вместо Destroy. Объекты из пула возвращаются в пул, объекты, стоящие в сцене
    // (враги уровня), просто выключаются: без уничтожения посреди боя.
    public static void Despawn(GameObject go)
    {
        using (DespawnMarker.Auto())
        {
            if (!Enabled) { Object.Destroy(go); return; }
            if (!go.activeSelf) return;                       // второй раз не возвращаем

            if (go.TryGetComponent(out PooledObject item)) item.Release();
            else go.SetActive(false);
        }
    }

    static PooledObject Take(GameObject prefab, Vector3 position)
    {
        if (!pools.TryGetValue(prefab, out ObjectPool<PooledObject> pool))
        {
            pool = MakePool(prefab);
            pools.Add(prefab, pool);
        }

        PooledObject item = pool.Get();
        item.transform.SetPositionAndRotation(position, Quaternion.identity);
        item.gameObject.SetActive(true);
        return item;
    }

    static ObjectPool<PooledObject> MakePool(GameObject prefab)
    {
        ObjectPool<PooledObject> pool = null;
        pool = new ObjectPool<PooledObject>(
            createFunc: () =>
            {
                GameObject go = Object.Instantiate(prefab);
                go.SetActive(false);
                PooledObject item = go.AddComponent<PooledObject>();
                item.Init(pool);
                return item;
            },
            actionOnRelease: item => item.gameObject.SetActive(false),
            collectionCheck: false,
            defaultCapacity: 16);
        return pool;
    }
}
