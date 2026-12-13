using UnityEngine;

// Piso dañado: se rompe cuando un personaje pesado le cae encima.
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class FragileFloor : MonoBehaviour
{
    public float breakSpeed = 5f;   // caminar encima no basta
    public Sprite brokenSprite;

    void OnCollisionEnter2D(Collision2D hit)
    {
        var p = hit.collider.GetComponent<PlayerController2D>();
        if (p == null || !p.isHeavy) return;

        bool fromAbove = p.transform.position.y >= transform.position.y;
        if (fromAbove && Mathf.Abs(hit.relativeVelocity.y) >= breakSpeed)
        {
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().sprite = brokenSprite;
        }
    }
}
