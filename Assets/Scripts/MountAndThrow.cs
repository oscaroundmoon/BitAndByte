using UnityEngine;
using UnityEngine.InputSystem;

// Ponlo en Byte. Bit se monta con su tecla de acción; Byte lo lanza con la suya.
[RequireComponent(typeof(PlayerController2D))]
public class MountAndThrow : MonoBehaviour
{
    public PlayerController2D bit;
    public Transform seat;            // hijo vacío sobre la cabeza de Byte
    public float mountDistance = 2f;
    public float throwHeight = 3.5f;  // sumado a la altura de la cabeza llega a unas 5 baldosas
    public float throwSpeedX = 6f;

    PlayerController2D carrier;
    Rigidbody2D bitBody;
    bool mounted;

    void Awake()
    {
        carrier = GetComponent<PlayerController2D>();
        bitBody = bit.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (!mounted)
        {
            bool near = Vector2.Distance(transform.position, bit.transform.position) < mountDistance;
            if (near && bit.ActionPressed) Mount();
            return;
        }

        bit.transform.position = seat.position;

        if (carrier.ActionPressed)
            Release(new Vector2(carrier.Facing * throwSpeedX, bit.JumpSpeed(throwHeight)));
        else if (Keyboard.current[bit.jumpKey].wasPressedThisFrame)
            Release(new Vector2(0f, bit.JumpSpeed(1.5f)));
    }

    void Mount()
    {
        mounted = true;
        bitBody.linearVelocity = Vector2.zero;
        bitBody.simulated = false;
        bit.transform.position = seat.position;
    }

    void Release(Vector2 velocity)
    {
        mounted = false;
        bitBody.position = seat.position;
        bitBody.simulated = true;
        bit.Launch(velocity);
    }
}
