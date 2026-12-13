using UnityEngine;

// Para agua, portal, fragmentos y chispas.
// Si el objeto tiene Animator (Animaciones/Bucles) el Animator hace el bucle; si no, cambia los cuadros por código.
[RequireComponent(typeof(SpriteRenderer))]
public class LoopSprite : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 8f;

    bool usaAnimator;

    void Awake()
    {
        var a = GetComponent<Animator>();
        usaAnimator = a != null && a.runtimeAnimatorController != null;
    }

    void Update()
    {
        if (usaAnimator) return;
        if (frames.Length > 0)
            GetComponent<SpriteRenderer>().sprite = frames[(int)(Time.time * fps) % frames.Length];
    }
}
