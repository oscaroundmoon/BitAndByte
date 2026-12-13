using UnityEngine;

// Efecto de un solo uso (descarga, impacto): reproduce sus cuadros y se destruye.
[RequireComponent(typeof(SpriteRenderer))]
public class EfectoTemporal : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 14f;

    SpriteRenderer sprite;
    float inicio;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        inicio = Time.time;
    }

    public void Voltear(bool izquierda)
    {
        sprite.flipX = izquierda;
    }

    void Update()
    {
        int i = (int)((Time.time - inicio) * fps);
        if (frames == null || i >= frames.Length) { Destroy(gameObject); return; }
        sprite.sprite = frames[i];
    }
}
