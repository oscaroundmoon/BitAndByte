using UnityEngine;

// Banda de datos. Collider sólido en la capa Ground; sus segmentos son hijos.
public class Conveyor : MonoBehaviour
{
    public float speed = 4f;
    public int direction = -1;           // -1 izquierda, 1 derecha
    public SpriteRenderer[] segments;
    public Sprite[] frames;              // los 4 cuadros de banda_4f

    public float Velocity => speed * direction;

    public void Reverse() { direction = -direction; }   // llámalo desde un nodo

    void Update()
    {
        if (frames == null || frames.Length == 0) return;

        Sprite frame = frames[(int)(Time.time * 12f) % frames.Length];
        foreach (var segment in segments)
        {
            segment.sprite = frame;
            segment.flipX = direction < 0;
        }
    }
}
