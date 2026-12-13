using UnityEngine;

// Para agua, portal, fragmentos y chispas.
[RequireComponent(typeof(SpriteRenderer))]
public class LoopSprite : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 8f;

    void Update()
    {
        if (frames.Length > 0)
            GetComponent<SpriteRenderer>().sprite = frames[(int)(Time.time * fps) % frames.Length];
    }
}
