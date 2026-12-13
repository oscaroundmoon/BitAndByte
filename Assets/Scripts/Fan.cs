using UnityEngine;

// Corriente de aire: solo levanta a quien no es pesado. Collider alto como Is Trigger.
public class Fan : MonoBehaviour
{
    public float liftSpeed = 7f;
    public float acceleration = 60f;

    void OnTriggerStay2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p == null || p.isHeavy) return;

        Rigidbody2D body = other.attachedRigidbody;
        Vector2 v = body.linearVelocity;
        v.y = Mathf.MoveTowards(v.y, liftSpeed, acceleration * Time.fixedDeltaTime);
        body.linearVelocity = v;
    }
}
