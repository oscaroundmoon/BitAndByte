using System.Collections;
using UnityEngine;

// Gusano: patrulla como el Bug, pero no se aplasta. Bit lo aturde y Byte lo golpea.
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class Gusano : Enemigo
{
    public float speed = 1.2f;
    public float range = 1.5f;
    public Sprite[] walk;      // gusano_mover (4 cuadros)
    public Sprite[] die;       // gusano_morir (3 cuadros)
    public float walkFps = 7f;

    [Header("Detección")]
    public float deteccion = 5f;            // distancia a la que ve a un jugador
    public float memoriaPersecucion = 4f;   // sigue persiguiendo este tiempo después de perder de vista al jugador
    public float alturaDeteccion = 2f;      // diferencia de altura máxima para verlo
    public float velocidadPersecucion = 2.2f;
    public float distanciaMaxima = 4f;      // cuánto se aleja de su punto de origen persiguiendo
    public float duracionAlerta = 1f;       // cuánto se ve el "!" cuando detecta a alguien

    Rigidbody2D body;
    SpriteRenderer sprite;
    float startX;
    int direction = -1;
    Animator animator;
    bool usaAnimator;
    static readonly int pAturdido = Animator.StringToHash("Aturdido");
    static readonly int pMuerto = Animator.StringToHash("Muerto");

    // "!" que aparece al detectar a un jugador
    Transform alerta;
    SpriteRenderer alertaSr;
    float alertaDesde = -99f;
    bool veAntes;
    Transform ultimoObjetivo;
    float ultimaVista = -99f;
    static Sprite signo;

    protected override void Awake()
    {
        base.Awake();
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        usaAnimator = animator != null && animator.runtimeAnimatorController != null;
        startX = transform.position.x;
        // persigue más lejos y por más tiempo, pero lo detecta desde la distancia de siempre
        distanciaMaxima = Mathf.Max(distanciaMaxima, 9f);
        velocidadPersecucion = Mathf.Max(velocidadPersecucion, 2.4f);
        body.freezeRotation = true;
        CrearAlerta();
    }

    void FixedUpdate()
    {
        if (Muerto) return;
        if (Aturdido)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            return;
        }

        var objetivo = JugadorMasCercano();
        if (objetivo != null) { ultimoObjetivo = objetivo; ultimaVista = Time.time; }
        else if (ultimoObjetivo != null && Time.time < ultimaVista + memoriaPersecucion) objetivo = ultimoObjetivo;   // lo recuerda un rato
        if (objetivo != null && !veAntes && Time.time > alertaDesde + duracionAlerta + 0.5f)
            alertaDesde = Time.time;                 // acaba de detectar a alguien: sale el "!"
        veAntes = objetivo != null;
        if (objetivo != null)
        {
            float dx = objetivo.position.x - transform.position.x;
            direction = dx < 0 ? -1 : 1;
            bool enLimite = (direction > 0 && transform.position.x >= startX + distanciaMaxima)
                         || (direction < 0 && transform.position.x <= startX - distanciaMaxima);
            float vx = (Mathf.Abs(dx) < 0.3f || enLimite) ? 0f : direction * velocidadPersecucion;
            body.linearVelocity = new Vector2(vx, body.linearVelocity.y);
            return;
        }

        // sin nadie cerca: patrulla (si se alejó persiguiendo, vuelve a su zona)
        if (transform.position.x > startX + range) direction = -1;
        if (transform.position.x < startX - range) direction = 1;
        body.linearVelocity = new Vector2(direction * speed, body.linearVelocity.y);
    }

    // El jugador más cercano que esté dentro del radio de detección y a una altura parecida
    Transform JugadorMasCercano()
    {
        Transform mejor = null;
        float mejorDist = deteccion;
        foreach (var j in FindObjectsByType<PlayerController2D>())
        {
            Vector2 d = j.transform.position - transform.position;
            if (Mathf.Abs(d.y) > alturaDeteccion) continue;
            if (Mathf.Abs(d.x) < mejorDist) { mejorDist = Mathf.Abs(d.x); mejor = j.transform; }
        }
        return mejor;
    }

    void Update()
    {
        ActualizarAlerta();
        if (Muerto || walk.Length == 0) return;

        if (Aturdido)
        {
            // quieto en el primer cuadro y parpadeando en amarillo
            if (usaAnimator) animator.SetBool(pAturdido, true);
            else sprite.sprite = walk[0];
            sprite.color = (int)(Time.time * 10f) % 2 == 0 ? new Color(1f, 0.94f, 0.6f) : Color.white;
            return;
        }

        sprite.color = Color.white;
        if (usaAnimator) animator.SetBool(pAturdido, false);
        else sprite.sprite = walk[(int)(Time.time * walkFps) % walk.Length];
        sprite.flipX = direction < 0;
    }

    // Si no está aturdido, hace daño al jugador (igual que el Bug).
    // Stay también: si se le pasa el aturdimiento con alguien encima, lo daña.
    void OnCollisionEnter2D(Collision2D hit) { Tocar(hit); }
    void OnCollisionStay2D(Collision2D hit) { Tocar(hit); }

    void Tocar(Collision2D hit)
    {
        if (Muerto || Aturdido) return;
        var p = hit.collider.GetComponent<PlayerController2D>();
        if (p == null) return;
        if (ControlNivel.Instancia != null && ControlNivel.Instancia.EscudoActivo) return;
        p.Respawn();
    }

    // ───────── "!" de alerta (pixel art generado en código, 7×13 px a 16 por unidad) ─────────
    void CrearAlerta()
    {
        var go = new GameObject("Alerta");
        alerta = go.transform;
        alerta.SetParent(transform, false);
        alerta.localPosition = new Vector3(0f, 0.7f, 0f);
        alertaSr = go.AddComponent<SpriteRenderer>();
        alertaSr.sprite = Signo();
        alertaSr.sortingLayerID = sprite.sortingLayerID;
        alertaSr.sortingOrder = sprite.sortingOrder + 10;
        alertaSr.enabled = false;
    }

    void ActualizarAlerta()
    {
        if (alertaSr == null) return;
        float t = Time.time - alertaDesde;
        if (Muerto || Aturdido || t < 0f || t > duracionAlerta)
        {
            alertaSr.enabled = false;
            return;
        }
        alertaSr.enabled = true;
        // salta al aparecer y se queda temblando un poco
        float k = Mathf.Clamp01(t / 0.18f);
        float escala = k < 1f ? Mathf.Lerp(0.4f, 1.25f, k) : Mathf.Lerp(1.25f, 1f, Mathf.Clamp01((t - 0.18f) / 0.12f));
        alerta.localScale = new Vector3(escala, escala, 1f);
        float salto = k < 1f ? 0.25f * k : 0.25f * Mathf.Max(0f, 1f - (t - 0.18f) / 0.15f);
        alerta.localPosition = new Vector3(0f, 0.7f + salto, 0f);
        alertaSr.color = (t > duracionAlerta - 0.25f && (int)(Time.time * 20f) % 2 == 0) ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
    }

    public static Sprite Signo()
    {
        if (signo != null) return signo;
        string[] f =
        {
            ".OOOOO.",
            "OHYYYSO",
            "OHYYYSO",
            "OHYYYSO",
            ".OHYSO.",
            ".OHYSO.",
            "..OYO..",
            "..OOO..",
            ".......",
            "..OOO..",
            ".OHYSO.",
            ".OYYSO.",
            "..OOO..",
        };
        var colores = new System.Collections.Generic.Dictionary<char, Color32>
        {
            ['O'] = new Color32(27, 16, 48, 255),      // contorno
            ['H'] = new Color32(255, 247, 168, 255),   // brillo
            ['Y'] = new Color32(255, 210, 63, 255),    // cuerpo
            ['S'] = new Color32(240, 138, 36, 255),    // sombra
        };
        int ancho = f[0].Length, alto = f.Length;
        var tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[ancho * alto];
        for (int y = 0; y < alto; y++)
            for (int x = 0; x < ancho; x++)
            {
                char c = f[alto - 1 - y][x];
                px[y * ancho + x] = colores.TryGetValue(c, out var col) ? col : new Color32(0, 0, 0, 0);
            }
        tex.SetPixels32(px);
        tex.Apply();
        signo = Sprite.Create(tex, new Rect(0, 0, ancho, alto), new Vector2(0.5f, 0f), 16f);
        return signo;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(deteccion * 2f, alturaDeteccion * 2f, 0f));
    }

    protected override void Morir()
    {
        Muerto = true;
        sprite.color = Color.white;
        body.simulated = false;
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.aplastar);
        if (usaAnimator) animator.SetBool(pMuerto, true);
        StartCoroutine(AnimarMuerte());
    }

    IEnumerator AnimarMuerte()
    {
        if (usaAnimator)
        {
            // el Animator reproduce los cuadros de muerte; aquí solo se espera a que terminen
            yield return new WaitForSeconds(die.Length * 0.15f);
            Destroy(gameObject);
            yield break;
        }
        foreach (var frame in die)
        {
            sprite.sprite = frame;
            yield return new WaitForSeconds(0.15f);
        }
        Destroy(gameObject);
    }
}
