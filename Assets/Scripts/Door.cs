using System.Collections;
using UnityEngine;

// Reja que sube y deja pasar.
public class Door : MonoBehaviour
{
    public Sprite[] openFrames;      // los 5 cuadros de reja_5f
    public Collider2D blocker;
    public float frameTime = 0.1f;

    bool opened;
    Animator animator;
    bool usaAnimator;
    static readonly int pEstado = Animator.StringToHash("Estado");   // 0 cerrada, 1 abrir, 2 cerrar

    void Awake()
    {
        animator = GetComponent<Animator>();
        usaAnimator = animator != null && animator.runtimeAnimatorController != null;
    }

    public void Open()
    {
        if (opened) return;
        opened = true;
        if (usaAnimator) animator.SetInteger(pEstado, 1);
        StartCoroutine(Animate());
    }

    // Vuelve a bajar la reja (la usa el jefe al empezar la pelea) y se puede volver a abrir con Open()
    public void Cerrar()
    {
        StopAllCoroutines();
        opened = false;
        if (usaAnimator) animator.SetInteger(pEstado, 2);
        StartCoroutine(Close());
    }

    IEnumerator Close()
    {
        var sprite = GetComponent<SpriteRenderer>();
        if (blocker != null) blocker.enabled = true;
        for (int i = openFrames.Length - 1; i >= 0; i--)
        {
            if (!usaAnimator) sprite.sprite = openFrames[i];
            yield return new WaitForSeconds(frameTime);
        }
    }

    IEnumerator Animate()
    {
        var sprite = GetComponent<SpriteRenderer>();
        // El collider se quita a media animación: así nadie se queda empujando una reja que ya está subiendo
        for (int i = 0; i < openFrames.Length; i++)
        {
            if (!usaAnimator) sprite.sprite = openFrames[i];
            if (i == 1 && blocker != null) blocker.enabled = false;
            yield return new WaitForSeconds(frameTime);
        }
        if (blocker != null) blocker.enabled = false;
    }
}
