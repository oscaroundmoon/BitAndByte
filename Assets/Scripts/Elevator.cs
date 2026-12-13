using UnityEngine;

// Plataforma con Rigidbody2D en Kinematic.
[RequireComponent(typeof(Rigidbody2D))]
public class Elevator : MonoBehaviour
{
    public float rise = 5f;      // baldosas que sube
    public float speed = 1.5f;

    Rigidbody2D body;
    Vector2 target;
    bool moving;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        target = body.position + Vector2.up * rise;
    }

    public void Activate() { moving = true; }

    void FixedUpdate()
    {
        if (moving)
            body.MovePosition(Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime));
    }
}
