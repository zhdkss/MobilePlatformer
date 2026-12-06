using UnityEngine;

// Платформа ездит между двумя точками. Кинематическое тело на слое Ground:
// PlayerController сам везёт игрока, который стоит сверху.
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    public Vector2 pointA;
    public Vector2 pointB;
    public float speed = 1.5f;
    public float waitTime = 0.4f;     // постоят на краю

    Vector2 target;
    float waitLeft;

    void Start()
    {
        transform.position = pointA;
        target = pointB;
    }

    void FixedUpdate()
    {
        if (waitLeft > 0f) { waitLeft -= Time.fixedDeltaTime; return; }

        Vector2 pos = Vector2.MoveTowards(transform.position, target, speed * Time.fixedDeltaTime);
        transform.position = pos;
        if ((pos - target).sqrMagnitude < 0.0001f)
        {
            target = target == pointB ? pointA : pointB;
            waitLeft = waitTime;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pointA, pointB);
    }
}
