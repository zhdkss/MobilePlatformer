using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Tools > Gem Runner > Release 2: делает три уровня интереснее.
// Платформы-лесенки, камни дугами над ямами, сердца, шипы, новые враги, едущие платформы.
// Можно запускать один раз на сцену: после запуска в сцене появляется объект LevelBoost.
public static class LevelBoostMenu
{
    class Plan
    {
        public string scene;
        public int[][] platforms;                // x, y (ряд тайлов), длина
        public float[][] gems, hearts, spikes;   // x, y
        public float[][] patrollers, shooters, chargers;  // x, y
        public float[][] movers;                 // x1, y1, x2, y2, длина, скорость
        public string levelData;
        public int gemsToExit;
    }

    // Верх земли y = -4. Прыжок игрока около 2.8 клетки вверх и 5 клеток вдаль.
    static readonly Plan[] Plans =
    {
        new Plan
        {
            scene = "Level1", levelData = "Level_01", gemsToExit = 8,
            platforms = new[] { new[]{4,-3,2}, new[]{11,-3,2}, new[]{21,-3,2}, new[]{29,-3,3}, new[]{32,-1,2}, new[]{40,-3,2} },
            gems = new[]
            {
                new[]{-6f,-2.8f}, new[]{-5f,-2.2f}, new[]{-4f,-2.8f},
                new[]{4.5f,-1.5f}, new[]{11.5f,-1.5f}, new[]{12.5f,-1.5f},
                new[]{13f,-2.6f}, new[]{14f,-2.6f},
                new[]{25.5f,-2.8f}, new[]{26.5f,-2.2f},
                new[]{30.5f,-1.5f}, new[]{32.5f,0.5f}, new[]{40.5f,-1.5f}, new[]{41.5f,-1.5f},
            },
            hearts = new[] { new[]{21.5f,-1.4f} },
            spikes = new[] { new[]{9f,-3.6f} },
            patrollers = new[] { new[]{19f,-3.65f}, new[]{31f,-3.65f} },
            movers = new[] { new[]{25.5f,-4.5f, 27.5f,-4.5f, 3f, 1.5f} },
        },
        new Plan
        {
            scene = "Level2", levelData = "Level_02", gemsToExit = 10,
            platforms = new[] { new[]{6,1,2}, new[]{16,-3,2}, new[]{19,-1,3}, new[]{32,-3,2}, new[]{36,-3,2}, new[]{43,-3,2} },
            gems = new[]
            {
                new[]{-12.5f,-3.2f}, new[]{16.5f,-1.5f}, new[]{17.5f,-1.5f},
                new[]{19.5f,0.5f}, new[]{20.5f,0.5f}, new[]{21.5f,0.5f},
                new[]{32.5f,-1.5f}, new[]{36.5f,-1.5f}, new[]{43.5f,-1.5f}, new[]{44.5f,-1.5f},
            },
            hearts = new[] { new[]{-1f,-0.4f}, new[]{37f,-1.4f} },
            spikes = new[] { new[]{45.5f,-3.6f} },
            shooters = new[] { new[]{17.5f,-3.75f}, new[]{41f,-3.75f} },
            chargers = new[] { new[]{47f,-3.85f} },
            movers = new[] { new[]{25.5f,-4.5f, 27.5f,-4.5f, 3f, 2f} },
        },
        new Plan
        {
            scene = "Level3_Boss", levelData = "Level_03", gemsToExit = 0,
            platforms = new[] { new[]{31,-3,2}, new[]{36,-3,2}, new[]{43,-3,2}, new[]{46,-1,2} },
            gems = new[] { new[]{31.5f,-1.5f}, new[]{36.5f,-1.5f}, new[]{46.5f,0.5f} },
            hearts = new[] { new[]{37f,-1.4f}, new[]{43.5f,-1.4f} },
            movers = new[] { new[]{26f,-4.5f, 28f,-4.5f, 3f, 2f} },
        },
    };

    [MenuItem("Tools/Gem Runner/Release 2 - Improve Levels")]
    static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (Plan plan in Plans) Boost(plan);
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity");
        Debug.Log("Levels improved. Play each level once and move anything that looks wrong.");
    }

    static void Boost(Plan plan)
    {
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/" + plan.scene + ".unity", OpenSceneMode.Single);
        if (GameObject.Find("LevelBoost") != null) { Debug.Log(plan.scene + " is already improved."); return; }

        Tilemap tm = Object.FindAnyObjectByType<Tilemap>();
        TileBase tile = tm.GetTile(new Vector3Int(-11, -2, 0));       // тайл платформы из старого уровня
        Sprite sprite = tm.GetSprite(new Vector3Int(-11, -2, 0));
        TilemapRenderer tr = tm.GetComponent<TilemapRenderer>();

        foreach (int[] p in plan.platforms)
            for (int i = 0; i < p[2]; i++) tm.SetTile(new Vector3Int(p[0] + i, p[1], 0), tile);

        GameObject gem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gem.prefab");
        GameObject heart = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Heart.prefab");
        GameObject spikes = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Spikes.prefab");
        Place(gem, plan.gems, scene);
        Place(heart, plan.hearts, scene);
        Place(spikes, plan.spikes, scene);

        Enemies(plan.patrollers, EnemySpawnerMenu.AddPatroller);
        Enemies(plan.shooters, EnemySpawnerMenu.AddShooter);
        Enemies(plan.chargers, EnemySpawnerMenu.AddCharger);

        if (plan.movers != null)
            foreach (float[] m in plan.movers) MakeMover(m, sprite, tr);

        EditorApplication.ExecuteMenuItem("Tools/Gem Runner/Data 2 - Assign Stats In Open Scene");

        LevelData data = AssetDatabase.LoadAssetAtPath<LevelData>("Assets/Data/" + plan.levelData + ".asset");
        if (data != null) { data.gemsToExit = plan.gemsToExit; EditorUtility.SetDirty(data); }

        new GameObject("LevelBoost");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void Place(GameObject prefab, float[][] spots, Scene scene)
    {
        if (spots == null || prefab == null) return;
        foreach (float[] s in spots)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            go.transform.position = new Vector3(s[0], s[1], 0f);
        }
    }

    static void Enemies(float[][] spots, System.Action create)
    {
        if (spots == null) return;
        foreach (float[] s in spots)
        {
            create();
            Selection.activeGameObject.transform.position = new Vector3(s[0], s[1], 0f);
        }
    }

    static void MakeMover(float[] m, Sprite sprite, TilemapRenderer tr)
    {
        int len = Mathf.RoundToInt(m[4]);
        GameObject go = new GameObject("MovingPlatform");
        go.layer = LayerMask.NameToLayer("Ground");          // игрок и пули считают её землёй
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(len, 1f);

        for (int i = 0; i < len; i++)
        {
            GameObject cell = new GameObject("Tile" + i);
            cell.transform.SetParent(go.transform, false);
            cell.transform.localPosition = new Vector3(i - (len - 1) / 2f, 0f, 0f);
            SpriteRenderer sr = cell.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = tr.sortingLayerID;
            sr.sortingOrder = tr.sortingOrder;
        }

        MovingPlatform mp = go.AddComponent<MovingPlatform>();
        mp.pointA = new Vector2(m[0], m[1]);
        mp.pointB = new Vector2(m[2], m[3]);
        mp.speed = m[5];
        go.transform.position = mp.pointA;
    }
}
