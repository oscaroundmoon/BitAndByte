using UnityEngine;

// Base común para placas y nodos: algo que está encendido (1) o apagado (0).
public abstract class BinaryInput : MonoBehaviour
{
    public bool IsOn { get; protected set; }
}
