using UnityEngine;

// Agua o datos corruptos. Collider como Is Trigger.
public class Hazard : MonoBehaviour
{
    public bool killsEveryone;   // nivel 2: foso que también daña a Byte

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p != null && (killsEveryone || p.diesInWater)) p.Respawn(true);
    }
}
