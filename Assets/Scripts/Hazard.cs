using UnityEngine;

public class Hazard : MonoBehaviour
{
    public int damage = 1;
    public bool destroyOnHit;     // для огненного шара
    [HideInInspector] public bool passThroughGround;   // шары босса летят сквозь платформы арены

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf) return;      // уже вернулся в пул
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player == null)
        {
            // летящий огненный шар (у него есть Rigidbody2D) разбивается о стену; шипы стоят на земле и не трогаются
            if (destroyOnHit && !passThroughGround && Bullet.IsGround(other) && GetComponent<Rigidbody2D>() != null) Pool.Despawn(gameObject);
            return;
        }
        player.TakeDamage(damage);
        if (destroyOnHit) Pool.Despawn(gameObject);
    }
}