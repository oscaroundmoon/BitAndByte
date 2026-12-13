using UnityEngine;
using UnityEngine.Events;

// Nodo que Bit activa. Necesita un collider marcado como Is Trigger.
public class NodeSwitch : BinaryInput
{
    public bool canTurnOff;          // actívalo en los nodos del acertijo binario
    public Sprite offSprite, onSprite;
    public UnityEvent onActivated;   // ej. Door.Open o Elevator.Activate

    PlayerController2D user;
    SpriteRenderer sprite;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p != null && p.canUseNodes) user = p;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (user != null && other.gameObject == user.gameObject) user = null;
    }

    void Update()
    {
        if (user == null || !user.ActionPressed) return;
        if (IsOn && !canTurnOff) return;

        IsOn = !IsOn;
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);   
        if (sprite != null) sprite.sprite = IsOn ? onSprite : offSprite;
        if (IsOn) onActivated?.Invoke();
    }
}
