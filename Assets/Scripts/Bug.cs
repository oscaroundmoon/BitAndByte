using UnityEngine;

// Enemigo que patrulla. Byte lo aplasta si le cae encima; Bit y Byte lo eliminan con su ataque.
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class Bug : MonoBehaviour
{
    public float speed = 1.5f;
    public float range = 2f;
    public Sprite[] walk;
    public Sprite squashed;

    Rigidbody2D body;
    SpriteRenderer sprite;
    float startX;
    int direction = -1;
    bool dead;
    Animator animator;
    bool usaAnimator;
    static readonly int pAplastado = Animator.StringToHash("Aplastado");

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        usaAnimator = animator != null && animator.runtimeAnimatorController != null;
        startX = transform.position.x;
        body.freezeRotation = true;
        ChoqueEnemigos.Registrar(gameObject);
    }

    void FixedUpdate()
    {
        if (dead) return;
        if (transform.position.x > startX + range) direction = -1;
        if (transform.position.x < startX - range) direction = 1;
        body.linearVelocity = new Vector2(direction * speed, body.linearVelocity.y);
    }

    void Update()
    {
        if (dead || walk.Length == 0) return;
        if (!usaAnimator) sprite.sprite = walk[(int)(Time.time * 8f) % walk.Length];
        sprite.flipX = direction < 0;
    }

    void OnCollisionEnter2D(Collision2D hit)
    {
        var p = hit.collider.GetComponent<PlayerController2D>();
        if (p == null || dead) return;

        bool fromAbove = p.GetComponent<Collider2D>().bounds.min.y > transform.position.y + 0.3f;
        if (p.isHeavy && fromAbove) Aplastar();
        else if (ControlNivel.Instancia == null || !ControlNivel.Instancia.EscudoActivo) p.Respawn();
    }

    // Lo usan el aplastón de Byte y los ataques
    public void Aplastar()
    {
        if (dead) return;
        dead = true;
        if (ControlNivel.Instancia != null) ControlNivel.Instancia.SumarPuntos(100);
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.aplastar);
        if (usaAnimator) animator.SetBool(pAplastado, true);
        else sprite.sprite = squashed;
        body.simulated = false;
        Destroy(gameObject, 0.6f);
    }
}
