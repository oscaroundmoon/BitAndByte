using System.Collections;
using UnityEngine;

// Spyware: flota sobre el suelo y dispara a los jugadores.
// Bit lo aturde con la descarga (cae al piso) y Byte lo golpea mientras está aturdido.
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Spyware : Enemigo
{
    enum Estado { Flotando, Cayendo, Regresando }

    [Header("Sprites")]
    public Sprite[] flotar;        // spyware_flotar (4 cuadros)
    public Sprite[] disparar;      // spyware_disparar (2 cuadros)
    public Sprite[] morir;         // spyware_morir (3 cuadros)
    public Sprite[] bala;          // spyware_bala (2 cuadros)
    public float fpsFlotar = 6f;

    [Header("Comportamiento")]
    public float alcance = 9f;          // a qué distancia ve a un jugador
    public float alturaMax = 5f;        // diferencia de altura máxima para verlo
    public float cadencia = 2.2f;       // segundos entre disparos
    public float aviso = 0.35f;         // tiempo que se muestra "disparando" antes de soltar la bala
    public float velocidadBala = 6f;
    public float amplitudFlote = 0.16f;
    public float velocidadRegreso = 3f;
    public LayerMask suelo;             // Ground: para medir cuánto debe medir la zona de impacto

    [Header("Detección")]
    public float duracionAlerta = 1f;   // cuánto se ve el "!" cuando detecta a alguien

    // "!" de alerta (el mismo del gusano)
    Transform alerta;
    SpriteRenderer alertaSr;
    float alertaDesde = -99f;
    bool veAntes;
    Transform objetivoActual;
    float proximaBusqueda;

    Rigidbody2D body;
    SpriteRenderer sprite;
    BoxCollider2D cuerpo;
    BoxCollider2D zona;                 // trigger alto: deja que la descarga de Bit le pegue aunque flote
    Estado estado = Estado.Flotando;
    Vector2 origen;
    float proximoDisparo;
    bool disparando;
    Animator animator;
    bool usaAnimator;
    static readonly int pAturdido = Animator.StringToHash("Aturdido");
    static readonly int pDisparando = Animator.StringToHash("Disparando");
    static readonly int pMuerto = Animator.StringToHash("Muerto");

    protected override void Awake()
    {
        base.Awake();
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        usaAnimator = animator != null && animator.runtimeAnimatorController != null;
        cuerpo = GetComponent<BoxCollider2D>();
        origen = transform.position;
        body.freezeRotation = true;
        proximoDisparo = Time.time + cadencia;
        PonerFlotando();
        CrearAlerta();

        // zona de impacto desde el suelo hasta la parte alta del sprite
        float dist = 6f;
        var hit = Physics2D.Raycast(origen, Vector2.down, 20f, suelo);
        if (hit.collider != null) dist = hit.distance;
        zona = gameObject.AddComponent<BoxCollider2D>();
        zona.isTrigger = true;
        zona.size = new Vector2(0.9f, dist + 1f);
        zona.offset = new Vector2(0f, (1f - dist) * 0.5f);
    }

    void PonerFlotando()
    {
        estado = Estado.Flotando;
        body.bodyType = RigidbodyType2D.Kinematic;
        body.linearVelocity = Vector2.zero;
        cuerpo.isTrigger = true;
        if (zona != null) zona.enabled = true;
    }

    void FixedUpdate()
    {
        if (Muerto) return;

        if (Aturdido && estado != Estado.Cayendo)
        {
            estado = Estado.Cayendo;
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 2f;
            cuerpo.isTrigger = false;
            if (zona != null) zona.enabled = false;
            StopAllCoroutines();
            disparando = false;
        }
        else if (!Aturdido && estado == Estado.Cayendo)
        {
            estado = Estado.Regresando;
            body.bodyType = RigidbodyType2D.Kinematic;
            body.linearVelocity = Vector2.zero;
            cuerpo.isTrigger = true;
        }

        if (estado == Estado.Regresando)
        {
            Vector2 destino = origen;
            Vector2 nueva = Vector2.MoveTowards(body.position, destino, velocidadRegreso * Time.fixedDeltaTime);
            body.MovePosition(nueva);
            if ((nueva - destino).sqrMagnitude < 0.0004f)
            {
                PonerFlotando();
                proximoDisparo = Time.time + cadencia;
            }
        }
        else if (estado == Estado.Flotando)
        {
            body.MovePosition(new Vector2(origen.x, origen.y + amplitudFlote * Mathf.Sin(Time.time * 3f)));
        }
    }

    void Update()
    {
        ActualizarAlerta();
        if (Muerto) return;
        if (usaAnimator)
        {
            animator.SetBool(pAturdido, estado == Estado.Cayendo);
            animator.SetBool(pDisparando, disparando);
        }

        if (estado == Estado.Cayendo)
        {
            // aturdido: quieto y parpadeando en amarillo
            if (!usaAnimator && flotar.Length > 0) sprite.sprite = flotar[0];
            sprite.color = (int)(Time.time * 10f) % 2 == 0 ? new Color(1f, 0.94f, 0.6f) : Color.white;
            return;
        }

        sprite.color = Color.white;

        if (!usaAnimator && !disparando && flotar.Length > 0)
            sprite.sprite = flotar[(int)(Time.time * fpsFlotar) % flotar.Length];

        if (estado == Estado.Flotando)
        {
            // busca jugadores 10 veces por segundo (solo los que ve de verdad, no a través de las losas)
            if (Time.time >= proximaBusqueda)
            {
                proximaBusqueda = Time.time + 0.1f;
                objetivoActual = JugadorCercano();
                if (objetivoActual != null && !veAntes)
                {
                    if (Time.time > alertaDesde + duracionAlerta + 0.5f) alertaDesde = Time.time;
                    // al detectar a alguien da tiempo de reaccionar antes del primer disparo
                    proximoDisparo = Mathf.Max(proximoDisparo, Time.time + 0.8f);
                }
                veAntes = objetivoActual != null;
            }
            if (!disparando && objetivoActual != null && Time.time >= proximoDisparo)
                StartCoroutine(Disparar(objetivoActual));
        }
        else veAntes = false;
    }

    // ¿hay losas (suelo, paredes) entre el spyware y el jugador?
    bool Tapado(Transform j)
    {
        int mascara = suelo.value != 0 ? suelo.value : LayerMask.GetMask("Ground");
        if (mascara == 0) return false;
        Vector2 desde = transform.position;
        var c = j.GetComponent<Collider2D>();
        Vector2 hasta = c != null ? (Vector2)c.bounds.center : (Vector2)j.position + Vector2.up * 0.5f;
        return Physics2D.Linecast(desde, hasta, mascara).collider != null;
    }

    Transform JugadorCercano()
    {
        Transform mejor = null;
        float mejorDist = alcance;
        foreach (var j in FindObjectsByType<PlayerController2D>())
        {
            Vector2 d = j.transform.position - transform.position;
            if (Mathf.Abs(d.y) > alturaMax) continue;
            if (d.magnitude < mejorDist && !Tapado(j.transform)) { mejorDist = d.magnitude; mejor = j.transform; }
        }
        return mejor;
    }

    IEnumerator Disparar(Transform objetivo)
    {
        disparando = true;
        float fin = Time.time + aviso;
        while (Time.time < fin && estado == Estado.Flotando)
        {
            if (!usaAnimator && disparar.Length > 0) sprite.sprite = disparar[(int)(Time.time * 8f) % disparar.Length];
            yield return null;
        }
        if (estado == Estado.Flotando && objetivo != null)
        {
            Vector2 desde = (Vector2)transform.position + Vector2.up * 0.5f;
            Vector2 hacia = (Vector2)objetivo.position + Vector2.up * 0.9f;
            CrearBala(desde, hacia - desde);
            Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
        }
        proximoDisparo = Time.time + cadencia;
        disparando = false;
    }

    void CrearBala(Vector2 pos, Vector2 dir)
    {
        var go = new GameObject("BalaSpyware");
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingLayerID = sprite.sortingLayerID;
        sr.sortingOrder = sprite.sortingOrder + 1;
        if (bala.Length > 0) sr.sprite = bala[0];
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var c = go.AddComponent<CircleCollider2D>();
        c.isTrigger = true;
        c.radius = 0.2f;
        go.AddComponent<SpywareBala>().Iniciar(dir, velocidadBala, bala);
    }

    // ───────── "!" de alerta ─────────
    void CrearAlerta()
    {
        var go = new GameObject("Alerta");
        alerta = go.transform;
        alerta.SetParent(transform, false);
        alerta.localPosition = new Vector3(0f, 0.9f, 0f);
        alertaSr = go.AddComponent<SpriteRenderer>();
        alertaSr.sprite = Gusano.Signo();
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
        float k = Mathf.Clamp01(t / 0.18f);
        float escala = k < 1f ? Mathf.Lerp(0.4f, 1.25f, k) : Mathf.Lerp(1.25f, 1f, Mathf.Clamp01((t - 0.18f) / 0.12f));
        alerta.localScale = new Vector3(escala, escala, 1f);
        float salto = k < 1f ? 0.25f * k : 0.25f * Mathf.Max(0f, 1f - (t - 0.18f) / 0.15f);
        alerta.localPosition = new Vector3(0f, 0.9f + salto, 0f);
        alertaSr.color = (t > duracionAlerta - 0.25f && (int)(Time.time * 20f) % 2 == 0) ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
    }

    protected override int Puntos => 300;

    protected override void Morir()
    {
        Muerto = true;
        sprite.color = Color.white;
        body.simulated = false;
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.aplastar);
        StopAllCoroutines();
        if (usaAnimator) animator.SetBool(pMuerto, true);
        StartCoroutine(AnimarMuerte());
    }

    IEnumerator AnimarMuerte()
    {
        if (usaAnimator)
        {
            yield return new WaitForSeconds(morir.Length * 0.15f);
            Destroy(gameObject);
            yield break;
        }
        foreach (var frame in morir)
        {
            sprite.sprite = frame;
            yield return new WaitForSeconds(0.15f);
        }
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, alcance);
    }
}
