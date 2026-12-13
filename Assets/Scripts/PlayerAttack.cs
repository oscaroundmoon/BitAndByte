using UnityEngine;
using UnityEngine.InputSystem;

// Ponlo en Bit (Tipo = Descarga) y en Byte (Tipo = Golpe).
[RequireComponent(typeof(PlayerController2D), typeof(SpriteRenderer))]
public class PlayerAttack : MonoBehaviour
{
    public enum Tipo { Descarga, Golpe }

    [Header("Ataque")]
    public Tipo tipo = Tipo.Descarga;
    public Key attackKey = Key.F;
    public float cooldown = 0.6f;
    [Tooltip("Mínimo de espera entre ataques (le gana al valor de cooldown de la escena para que no se pueda spamear)")]
    public float cooldownMinimoBit = 1.2f;
    public float cooldownMinimoByte = 1.6f;
    public float retrasoImpacto = 0.2f;   // cuánto tarda en pegar desde que pulsas la tecla

    [Header("Descarga (Bit)")]
    public float alcance = 5f;            // largo del rayo, igual al ancho del sprite de la descarga
    public float alturaOrigen = 0.7f;
    public LayerMask bloqueo;             // Ground: la descarga se detiene en las paredes

    [Header("Golpe (Byte)")]
    public Vector2 zonaGolpe = new Vector2(2.4f, 2.2f);
    public float distanciaGolpe = 1.6f;

    [Header("Efectos y animación")]
    public EfectoTemporal efectoPrefab;   // fx_descarga (Bit) o fx_impacto (Byte)
    public Sprite[] cuadrosAtaque;        // bit_ataque o byte_ataque (6 cuadros)
    public float fpsAtaque = 12f;

    PlayerController2D player;
    SpriteRenderer sprite;
    Animator animator;
    bool usaAnimator;
    static readonly int pAtaque = Animator.StringToHash("Ataque");
    float listoEn, impactoEn, ataqueHasta, ataqueInicio;
    bool pendiente;
    Transform barra;
    SpriteRenderer barraFondo, barraRelleno;

    void Awake()
    {
        player = GetComponent<PlayerController2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        usaAnimator = animator != null && animator.runtimeAnimatorController != null;
        cooldown = Mathf.Max(cooldown, tipo == Tipo.Descarga ? cooldownMinimoBit : cooldownMinimoByte);
        CrearBarra();
    }

    // Barrita sobre el personaje que se llena mientras el ataque se recarga
    void CrearBarra()
    {
        var go = new GameObject("BarraRecarga_" + name);
        barra = go.transform;
        barraFondo = JefeFx.Marca(barra, "Fondo", JefeFx.Centro, Vector2.zero, new Vector2(1.1f, 0.16f),
            new Color(0.05f, 0.03f, 0.1f, 0.9f), sprite.sortingLayerID, sprite.sortingOrder + 20);
        barraRelleno = JefeFx.Marca(barra, "Relleno", JefeFx.Izq, new Vector2(-0.5f, 0f), new Vector2(1f, 0.1f),
            tipo == Tipo.Descarga ? new Color(1f, 0.85f, 0.2f) : new Color(0.62f, 0.54f, 0.95f),
            sprite.sortingLayerID, sprite.sortingOrder + 21);
        go.SetActive(false);
    }

    void OnDestroy()
    {
        if (barra != null) Destroy(barra.gameObject);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || player.IsHurt) return;

        if (kb[attackKey].wasPressedThisFrame && Time.time >= listoEn)
        {
            listoEn = Time.time + cooldown;
            ataqueInicio = Time.time;
            ataqueHasta = Time.time + (cuadrosAtaque.Length > 0 ? cuadrosAtaque.Length / fpsAtaque : 0.4f);
            impactoEn = Time.time + retrasoImpacto;
            pendiente = true;
        }

        if (pendiente && Time.time >= impactoEn)
        {
            pendiente = false;
            if (tipo == Tipo.Descarga) Descargar();
            else Golpear();
        }
    }

    // Con Animator solo le avisa cuándo está atacando; sin Animator pone los cuadros a mano
    void LateUpdate()
    {
        ActualizarBarra();
        if (usaAnimator) { animator.SetBool(pAtaque, Time.time < ataqueHasta); return; }
        if (Time.time >= ataqueHasta || cuadrosAtaque.Length == 0) return;
        int i = Mathf.Min(cuadrosAtaque.Length - 1, (int)((Time.time - ataqueInicio) * fpsAtaque));
        sprite.sprite = cuadrosAtaque[i];
    }

    void ActualizarBarra()
    {
        if (barra == null) return;
        float restante = listoEn - Time.time;
        bool recargando = restante > 0f && !player.IsHurt && sprite.enabled;
        if (barra.gameObject.activeSelf != recargando) barra.gameObject.SetActive(recargando);
        if (!recargando) return;
        var caja = GetComponent<Collider2D>();
        float techo = caja != null ? caja.bounds.max.y : sprite.bounds.max.y;
        float cx = caja != null ? caja.bounds.center.x : sprite.bounds.center.x;
        barra.position = new Vector3(cx, techo + 0.4f, 0f);
        float k = 1f - Mathf.Clamp01(restante / cooldown);
        barraRelleno.transform.localScale = new Vector3(1f * k, 0.1f, 1f);
    }

    void Descargar()
    {
        Vector2 origen = (Vector2)transform.position + Vector2.up * alturaOrigen;
        Vector2 dir = Vector2.right * player.Facing;

        // el rayo se corta en la primera pared
        float largo = alcance;
        var pared = Physics2D.Raycast(origen, dir, alcance, bloqueo);
        if (pared.collider != null) largo = pared.distance;

        // golpea solo al primer enemigo que encuentre
        foreach (var h in Physics2D.RaycastAll(origen, dir, largo))
        {
            if (h.collider.gameObject == gameObject) continue;
            if (Afectar(h.collider, true)) { largo = h.distance; break; }
        }

        Efecto(origen + dir * (alcance * 0.5f));
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
    }

    void Golpear()
    {
        Vector2 centro = (Vector2)transform.position + new Vector2(player.Facing * distanciaGolpe, 1.1f);
        foreach (var c in Physics2D.OverlapBoxAll(centro, zonaGolpe, 0f))
        {
            if (c.gameObject == gameObject) continue;
            Afectar(c, false);
        }
        Efecto(centro);
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.golpe);
    }

    // true si el collider era un enemigo
    bool Afectar(Collider2D c, bool descarga)
    {
        var enemigo = c.GetComponent<Enemigo>();
        if (enemigo != null)
        {
            if (descarga) enemigo.RecibirDescarga();
            else enemigo.RecibirGolpe();
            return true;
        }
        var bug = c.GetComponent<Bug>();
        if (bug != null) { bug.Aplastar(); return true; }
        return false;
    }

    void Efecto(Vector2 posicion)
    {
        if (efectoPrefab == null) return;
        var e = Instantiate(efectoPrefab, posicion, Quaternion.identity);
        e.Voltear(player.Facing < 0);
    }

    // Dibuja la zona del golpe en la ventana Scene (solo para que ajustes el tamaño)
    void OnDrawGizmosSelected()
    {
        if (tipo != Tipo.Golpe) return;
        int f = Application.isPlaying && player != null ? player.Facing : 1;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + new Vector3(f * distanciaGolpe, 1.1f, 0f), zonaGolpe);
    }
}
