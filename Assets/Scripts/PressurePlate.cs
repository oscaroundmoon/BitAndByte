using UnityEngine;

// Placa de peso: la activa un personaje pesado (o una caja). Collider como Is Trigger.
public class PressurePlate : BinaryInput
{
    public Sprite upSprite, downSprite;
    public bool acceptsCrate;   // nivel 2: la caja también pesa

    SpriteRenderer sprite;
    int heavyCount;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other) { Count(other, 1); }
    void OnTriggerExit2D(Collider2D other) { Count(other, -1); }

    void Count(Collider2D other, int change)
    {
        var p = other.GetComponent<PlayerController2D>();
        bool player = p != null && p.isHeavy;
        bool crate = acceptsCrate && other.GetComponent<PushableCrate>() != null;
        if (!player && !crate) return;

        heavyCount = Mathf.Max(0, heavyCount + change);
        IsOn = heavyCount > 0;
        if (sprite != null) sprite.sprite = IsOn ? downSprite : upSprite;
    }
}
