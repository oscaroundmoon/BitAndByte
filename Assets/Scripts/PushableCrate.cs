using UnityEngine;

// La caja solo se mueve cuando Byte la toca de lado.
[RequireComponent(typeof(Rigidbody2D))]
public class PushableCrate : MonoBehaviour
{
    Rigidbody2D body;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        Lock();
    }

    void OnCollisionStay2D(Collision2D hit)
    {
        var player = hit.collider.GetComponent<PlayerController2D>();
        if (player == null || !player.canPush) return;

        bool fromSide = Mathf.Abs(hit.GetContact(0).normal.x) > 0.7f;
        if (fromSide) body.constraints = RigidbodyConstraints2D.FreezeRotation;
        else Lock();
    }

    void OnCollisionExit2D(Collision2D hit)
    {
        var player = hit.collider.GetComponent<PlayerController2D>();
        if (player != null && player.canPush) Lock();
    }

    void Lock()
    {
        body.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
    }
}
