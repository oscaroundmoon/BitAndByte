using UnityEngine;
using UnityEngine.InputSystem;

// Ponlo en Bit y en Byte. Cambia los valores en el Inspector de cada uno.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 7f;
    public float jumpHeight = 3.25f;   // en baldosas (1 baldosa = 1 unidad)
    public LayerMask groundMask;       // Ground y Crate

    [Header("Controles")]
    public Key leftKey = Key.A;
    public Key rightKey = Key.D;
    public Key jumpKey = Key.W;
    public Key actionKey = Key.E;

    [Header("Habilidades")]
    public bool isHeavy;       // Byte: placas, aplastar bugs
    public bool canPush;       // Byte
    public bool canUseNodes;   // Bit
    public bool diesInWater;   // Bit

    [HideInInspector] public Vector2 checkpoint;

    public bool Grounded { get; private set; }
    public float MoveInput { get; private set; }
    public int Facing { get; private set; } = 1;
    public float VerticalSpeed => body.linearVelocity.y;
    public bool ActionPressed => Keyboard.current != null && Keyboard.current[actionKey].wasPressedThisFrame;
    public bool IsHurt => Time.time < hurtUntil;

    Rigidbody2D body;
    BoxCollider2D box;
    SpriteRenderer sprite;
    bool jumpQueued, launched;
    float launchTime, hurtUntil, inmuneHasta;
    public const float DuracionInmunidad = 2f;   // después de un golpe no se puede recibir otro en este tiempo
    public bool Inmune => Time.time < inmuneHasta;
    float boostUntil, boost = 1f;   // Overclock
    Conveyor belt;     // banda sobre la que está (o de la que saltó)

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        body.freezeRotation = true;
        checkpoint = transform.position;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        MoveInput = (kb[rightKey].isPressed ? 1f : 0f) - (kb[leftKey].isPressed ? 1f : 0f);
        if (IsHurt) MoveInput = 0f;
        if (MoveInput != 0f) Facing = MoveInput > 0f ? 1 : -1;
        if (sprite != null)
        {
            sprite.flipX = Facing < 0;
            // tono verde-agua mientras el Firewall está activo
            bool escudo = ControlNivel.Instancia != null && ControlNivel.Instancia.EscudoActivo;
            var c = escudo ? new Color(0.55f, 1f, 0.85f) : Color.white;
            // parpadea mientras es inmune
            if (Inmune && (int)(Time.time * 14f) % 2 == 0) c.a = 0.3f;
            sprite.color = c;
        }
        if (kb[jumpKey].wasPressedThisFrame && Grounded && !IsHurt) jumpQueued = true;
    }

    void FixedUpdate()
    {
        if (!body.simulated) { jumpQueued = false; return; }

        Bounds b = box.bounds;
        Vector2 size = new Vector2(b.size.x * 0.9f, b.size.y);
        RaycastHit2D ground = Physics2D.BoxCast(b.center, size, 0f, Vector2.down, 0.08f, groundMask);
        Grounded = body.linearVelocity.y <= 2f && ground.collider != null;   // margen para el elevador

        // En el aire conserva el empuje de la banda; así no se puede cruzar a saltitos
        if (Grounded) belt = ground.collider.GetComponent<Conveyor>();
        float push = belt != null ? belt.Velocity : 0f;

        if (launched && Grounded && Time.time > launchTime + 0.2f) launched = false;

        Vector2 v = body.linearVelocity;
        // Mientras va lanzado conserva su impulso, salvo que el jugador lo corrija
        if (!launched || MoveInput != 0f) v.x = MoveInput * speed * (Time.time < boostUntil ? boost : 1f) + push;

        if (jumpQueued)
        {
            v.y = JumpSpeed(jumpHeight);
            jumpQueued = false;
            Sonidos.Instancia?.Sonar(Sonidos.Instancia.salto);   
        }
        body.linearVelocity = v;
    }

    // Velocidad necesaria para alcanzar cierta altura
    public float JumpSpeed(float height)
    {
        return Mathf.Sqrt(2f * Mathf.Abs(Physics2D.gravity.y) * body.gravityScale * height);
    }

    // Overclock: más velocidad durante unos segundos
    public void ActivarVelocidad(float multiplicador, float segundos)
    {
        boost = multiplicador;
        boostUntil = Time.time + segundos;
    }

    public void Launch(Vector2 velocity)
    {
        launched = true;
        belt = null;
        jumpQueued = false;
        launchTime = Time.time;
        Grounded = false;
        body.linearVelocity = velocity;
    }

    // Los peligros del escenario (agua, fosos) siempre lo mandan al checkpoint; los golpes de enemigos respetan la inmunidad
    public void Respawn(bool ignorarInmunidad = false)
    {
        if (IsHurt) return;
        if (Inmune && !ignorarInmunidad) return;
        if (ControlNivel.Instancia != null) ControlNivel.Instancia.PerderVida();

        body.linearVelocity = Vector2.zero;
        body.position = checkpoint;
        transform.position = checkpoint;
        launched = false;
        belt = null;
        jumpQueued = false;
        hurtUntil = Time.time + 0.6f;
        inmuneHasta = Time.time + DuracionInmunidad;
    }
}
