using UnityEngine;

// Memoria volátil: los bloques existen mientras la placa tenga peso, o para siempre al guardar.
public class PoweredPlatforms : MonoBehaviour
{
    public BinaryInput power;            // la placa
    public Collider2D[] blocks;          // cada uno con Sprite Renderer, capa Ground
    public Sprite offSprite, onSprite;   // ram_2f

    bool saved;

    public void Save() { saved = true; } // llámalo desde el nodo

    void Update()
    {
        bool on = saved || (power != null && power.IsOn);
        foreach (var block in blocks)
        {
            block.enabled = on;
            block.GetComponent<SpriteRenderer>().sprite = on ? onSprite : offSprite;
        }
    }
}
