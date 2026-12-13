using UnityEngine;

// Uno al inicio de cada zona. Collider alto como Is Trigger.
public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p != null) p.checkpoint = p.transform.position;
    }
}
