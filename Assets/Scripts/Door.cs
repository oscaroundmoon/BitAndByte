using System.Collections;
using UnityEngine;

// Reja que sube y deja pasar.
public class Door : MonoBehaviour
{
    public Sprite[] openFrames;      // los 5 cuadros de reja_5f
    public Collider2D blocker;
    public float frameTime = 0.1f;

    bool opened;

    public void Open()
    {
        if (opened) return;
        opened = true;
        StartCoroutine(Animate());
    }

    // Vuelve a bajar la reja (la usa el jefe al empezar la pelea) y se puede volver a abrir con Open()
    public void Cerrar()
    {
        StopAllCoroutines();
        opened = false;
        StartCoroutine(Close());
    }

    IEnumerator Close()
    {
        var sprite = GetComponent<SpriteRenderer>();
        if (blocker != null) blocker.enabled = true;
        for (int i = openFrames.Length - 1; i >= 0; i--)
        {
            sprite.sprite = openFrames[i];
            yield return new WaitForSeconds(frameTime);
        }
    }

    IEnumerator Animate()
    {
        var sprite = GetComponent<SpriteRenderer>();
        // El collider se quita a media animación: así nadie se queda empujando una reja que ya está subiendo
        for (int i = 0; i < openFrames.Length; i++)
        {
            sprite.sprite = openFrames[i];
            if (i == 1 && blocker != null) blocker.enabled = false;
            yield return new WaitForSeconds(frameTime);
        }
        if (blocker != null) blocker.enabled = false;
    }
}
