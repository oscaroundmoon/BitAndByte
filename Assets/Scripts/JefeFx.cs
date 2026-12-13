using System.Collections;
using UnityEngine;

// Efectos del jefe (avisos y ataques glitch). Todo hereda de JefeFx para limpiarlo al terminar la pelea.
public class JefeFx : MonoBehaviour
{
    public static readonly Color Cian = new Color(0.36f, 1f, 0.75f);
    public static readonly Color Magenta = new Color(1f, 0.25f, 0.78f);
    public static readonly Color Rojo = new Color(1f, 0.24f, 0.35f);

    static Sprite centro, abajo, izq, exclamacion;

    static Sprite Pix(Vector2 pivote)
    {
        var t = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        t.SetPixel(0, 0, Color.white);
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, 1, 1), pivote, 1f);
    }

    public static Sprite Centro => centro != null ? centro : (centro = Pix(new Vector2(0.5f, 0.5f)));
    public static Sprite Abajo => abajo != null ? abajo : (abajo = Pix(new Vector2(0.5f, 0f)));
    public static Sprite Izq => izq != null ? izq : (izq = Pix(new Vector2(0f, 0.5f)));

    // Signo de exclamación pixel art (blanco con borde oscuro; se tiñe con el color del renderer)
    public static Sprite Exclamacion
    {
        get
        {
            if (exclamacion != null) return exclamacion;
            string[] f =
            {
                ".ooooo.",
                "oo###oo",
                "o#####o",
                "o#####o",
                "o#####o",
                "oo###oo",
                ".o###o.",
                ".o###o.",
                "..ooo..",
                "..ooo..",
                ".oo#oo.",
                "o#####o",
                ".ooooo.",
            };
            int h = f.Length, w = 7;
            var t = new Texture2D(w, h) { filterMode = FilterMode.Point };
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    char c = f[h - 1 - y][x];
                    t.SetPixel(x, y, c == '#' ? Color.white : (c == 'o' ? new Color(0.08f, 0f, 0.1f, 1f) : Color.clear));
                }
            t.Apply();
            return exclamacion = Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 16f);
        }
    }

    public static SpriteRenderer Marca(Transform padre, string nombre, Sprite sp, Vector2 pos, Vector2 tam, Color color,
        int capa, int orden)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(tam.x, tam.y, 1f);
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = sp;
        r.color = color;
        r.sortingLayerID = capa;
        r.sortingOrder = orden;
        return r;
    }

    public static void Herir(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p == null) return;
        bool escudo = ControlNivel.Instancia != null && ControlNivel.Instancia.EscudoActivo;
        if (!escudo) p.Respawn();
    }
}

// "!" que parpadea sobre algo (el jefe o un punto del piso) mientras dura el aviso
public class AvisoSigno : JefeFx
{
    Transform seguir;
    Vector3 offset;
    float fin;
    SpriteRenderer r;

    public static AvisoSigno Crear(Transform seguir, Vector3 pos, float duracion, Color color, int capa, int orden, float escala = 1.4f)
    {
        var go = new GameObject("AvisoSigno");
        go.transform.position = pos;
        go.transform.localScale = new Vector3(escala, escala, 1f);
        var a = go.AddComponent<AvisoSigno>();
        a.seguir = seguir;
        a.offset = seguir != null ? pos - seguir.position : Vector3.zero;
        a.fin = Time.time + duracion;
        a.r = go.AddComponent<SpriteRenderer>();
        a.r.sprite = Exclamacion;
        a.r.color = color;
        a.r.sortingLayerID = capa;
        a.r.sortingOrder = orden;
        return a;
    }

    void Update()
    {
        if (Time.time >= fin) { Destroy(gameObject); return; }
        if (seguir != null) transform.position = seguir.position + offset;
        float t = Time.time * 14f;
        r.enabled = (int)t % 4 != 3;
        float latido = 1f + 0.12f * Mathf.Sin(Time.time * 18f);
        transform.localScale = new Vector3(latido * 1.4f, latido * 1.4f, 1f);
    }
}

// Línea fina que muestra hacia dónde va a disparar
public class LineaAviso : JefeFx
{
    float fin;
    SpriteRenderer r;
    Color c;

    public static void Crear(Vector2 desde, Vector2 dir, float largo, float duracion, Color color, int capa, int orden)
    {
        var go = new GameObject("LineaAviso");
        go.transform.position = desde;
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        go.transform.localScale = new Vector3(largo, 0.09f, 1f);
        var l = go.AddComponent<LineaAviso>();
        l.fin = Time.time + duracion;
        l.c = color;
        l.r = go.AddComponent<SpriteRenderer>();
        l.r.sprite = Izq;
        l.r.color = color;
        l.r.sortingLayerID = capa;
        l.r.sortingOrder = orden;
    }

    void Update()
    {
        if (Time.time >= fin) { Destroy(gameObject); return; }
        float resta = fin - Time.time;
        bool on = (int)(Time.time * (resta < 0.3f ? 30f : 14f)) % 2 == 0;
        r.color = new Color(c.r, c.g, c.b, on ? 0.9f : 0.25f);
    }
}

// Zona del piso que parpadea y luego se corrompe: hiere a quien la pise
public class SueloCorrupto : JefeFx
{
    BoxCollider2D zona;
    SpriteRenderer baseR;
    SpriteRenderer[] bloques;
    bool activo;

    public static SueloCorrupto Crear(float x, float y, float ancho, float aviso, float duracion, int capa, int orden)
    {
        var go = new GameObject("SueloCorrupto");
        go.transform.position = new Vector3(x, y, 0f);
        var s = go.AddComponent<SueloCorrupto>();
        s.baseR = Marca(go.transform, "Base", Abajo, Vector2.zero, new Vector2(ancho, 0.55f), new Color(1f, 0.25f, 0.78f, 0.25f), capa, orden);
        s.bloques = new SpriteRenderer[Mathf.Max(4, (int)(ancho * 1.4f))];
        for (int i = 0; i < s.bloques.Length; i++)
            s.bloques[i] = Marca(go.transform, "B", Abajo, Vector2.zero, new Vector2(0.4f, 0.4f), Cian, capa, orden + 1);
        s.zona = go.AddComponent<BoxCollider2D>();
        s.zona.isTrigger = true;
        s.zona.size = new Vector2(ancho, 0.5f);
        s.zona.offset = new Vector2(0f, 0.25f);
        s.zona.enabled = false;
        s.StartCoroutine(s.Rutina(ancho, aviso, duracion));
        return s;
    }

    void Mezclar(float ancho, bool fuerte)
    {
        foreach (var b in bloques)
        {
            b.transform.localPosition = new Vector3(Random.Range(-ancho / 2f + 0.2f, ancho / 2f - 0.2f), Random.Range(0f, 0.35f), 0f);
            float s = Random.Range(0.2f, 0.7f);
            b.transform.localScale = new Vector3(s, Random.Range(0.1f, 0.45f), 1f);
            b.color = fuerte ? (Random.value < 0.5f ? Cian : Magenta) : new Color(Magenta.r, Magenta.g, Magenta.b, 0.55f);
            b.enabled = Random.value < (fuerte ? 0.9f : 0.5f);
        }
    }

    IEnumerator Rutina(float ancho, float aviso, float duracion)
    {
        float fin = Time.time + aviso;
        float prox = 0f;
        while (Time.time < fin)
        {
            bool on = (int)(Time.time * 12f) % 2 == 0;
            baseR.color = new Color(Rojo.r, Rojo.g, Rojo.b, on ? 0.45f : 0.12f);
            if (Time.time >= prox) { Mezclar(ancho, false); prox = Time.time + 0.12f; }
            yield return null;
        }
        activo = true;
        zona.enabled = true;
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
        fin = Time.time + duracion;
        while (Time.time < fin)
        {
            baseR.color = new Color(0.12f, 0.02f, 0.2f, 0.9f);
            if (Time.time >= prox) { Mezclar(ancho, true); prox = Time.time + 0.07f; }
            // al final parpadea para avisar que se acaba
            if (fin - Time.time < 0.5f) baseR.enabled = (int)(Time.time * 16f) % 2 == 0;
            yield return null;
        }
        Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (activo) Herir(other);
    }
}

// Cable que brota del piso. Los magenta son reales (hieren); los turquesa son falsos.
public class CableFantasma : JefeFx
{
    public bool real;
    BoxCollider2D zona;
    SpriteRenderer cuerpo, nucleo, base_;
    float alto = 5.4f;
    bool activo;

    public static CableFantasma Crear(float x, float y, bool real, float aviso, int capa, int orden)
    {
        var go = new GameObject(real ? "CableReal" : "CableFalso");
        go.transform.position = new Vector3(x, y, 0f);
        var c = go.AddComponent<CableFantasma>();
        c.real = real;
        Color col = real ? JefeFx.Magenta : new Color(0.25f, 0.85f, 0.95f);
        c.cuerpo = Marca(go.transform, "Cuerpo", Abajo, Vector2.zero, new Vector2(0.55f, c.alto), new Color(col.r, col.g, col.b, 0.2f), capa, orden);
        c.nucleo = Marca(go.transform, "Nucleo", Abajo, Vector2.zero, new Vector2(0.16f, c.alto), col, capa, orden + 1);
        c.base_ = Marca(go.transform, "Base", Abajo, Vector2.zero, new Vector2(1.1f, 0.2f), col, capa, orden + 1);
        c.cuerpo.enabled = c.nucleo.enabled = false;
        c.zona = go.AddComponent<BoxCollider2D>();
        c.zona.isTrigger = true;
        c.zona.size = new Vector2(0.55f, c.alto);
        c.zona.offset = new Vector2(0f, c.alto / 2f);
        c.zona.enabled = false;
        c.StartCoroutine(c.Rutina(aviso, col));
        return c;
    }

    IEnumerator Rutina(float aviso, Color col)
    {
        float fin = Time.time + aviso;
        while (Time.time < fin)
        {
            bool on = (int)(Time.time * 12f) % 2 == 0;
            base_.color = new Color(col.r, col.g, col.b, on ? 1f : 0.35f);
            // se asoma un cachito del cable antes de salir
            float t = 1f - (fin - Time.time) / aviso;
            nucleo.enabled = t > 0.55f;
            nucleo.transform.localScale = new Vector3(0.16f, Mathf.Lerp(0.2f, 0.9f, (t - 0.55f) / 0.45f), 1f);
            yield return null;
        }
        // sale
        cuerpo.enabled = nucleo.enabled = true;
        activo = real;
        zona.enabled = real;
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.golpe);
        float ini = Time.time;
        float dur = 0.7f;
        while (Time.time < ini + dur)
        {
            float t = (Time.time - ini) / dur;
            float h = t < 0.15f ? Mathf.Lerp(0.1f, 1f, t / 0.15f) : (t > 0.8f ? Mathf.Lerp(1f, 0.05f, (t - 0.8f) / 0.2f) : 1f);
            cuerpo.transform.localScale = new Vector3(0.55f, alto * h, 1f);
            nucleo.transform.localScale = new Vector3(0.16f, alto * h, 1f);
            if (!real) // el falso se ve "transparente" y tiembla
            {
                float a = 0.5f + 0.2f * Mathf.Sin(Time.time * 30f);
                nucleo.color = new Color(0.25f, 0.85f, 0.95f, a);
                cuerpo.color = new Color(0.25f, 0.85f, 0.95f, 0.1f);
            }
            yield return null;
        }
        Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (activo) Herir(other);
    }
}

// Onda de choque que viaja pegada al piso: hay que saltarla
public class OndaSuelo : JefeFx
{
    float dir, vel, y, limiteMin, limiteMax;
    BoxCollider2D zona;
    SpriteRenderer r1, r2;

    public static void Crear(float x, float y, float dir, float vel, float limiteMin, float limiteMax, int capa, int orden)
    {
        var go = new GameObject("OndaSuelo");
        go.transform.position = new Vector3(x, y, 0f);
        var o = go.AddComponent<OndaSuelo>();
        o.dir = dir; o.vel = vel; o.y = y; o.limiteMin = limiteMin; o.limiteMax = limiteMax;
        o.r1 = Marca(go.transform, "A", Abajo, Vector2.zero, new Vector2(0.9f, 0.7f), JefeFx.Cian, capa, orden);
        o.r2 = Marca(go.transform, "B", Abajo, new Vector2(-dir * 0.45f, 0f), new Vector2(0.5f, 0.35f), JefeFx.Magenta, capa, orden + 1);
        o.zona = go.AddComponent<BoxCollider2D>();
        o.zona.isTrigger = true;
        o.zona.size = new Vector2(0.8f, 0.7f);
        o.zona.offset = new Vector2(0f, 0.35f);
    }

    void Update()
    {
        transform.position += Vector3.right * dir * vel * Time.deltaTime;
        bool on = (int)(Time.time * 20f) % 2 == 0;
        r1.color = on ? JefeFx.Cian : JefeFx.Magenta;
        r2.color = on ? JefeFx.Magenta : Color.white;
        float x = transform.position.x;
        if (x < limiteMin || x > limiteMax) Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        // si salta, la onda pasa por debajo
        if (other.bounds.min.y > y + 0.55f) return;
        Herir(other);
    }
}

// Marca en el piso donde va a caer el jefe: cuadro que se cierra
public class MarcaCaida : JefeFx
{
    float fin, inicio, ancho;
    SpriteRenderer[] lados = new SpriteRenderer[4];
    SpriteRenderer relleno;

    public static MarcaCaida Crear(float x, float y, float ancho, float duracion, int capa, int orden)
    {
        var go = new GameObject("MarcaCaida");
        go.transform.position = new Vector3(x, y, 0f);
        var m = go.AddComponent<MarcaCaida>();
        m.inicio = Time.time; m.fin = Time.time + duracion; m.ancho = ancho;
        m.relleno = Marca(go.transform, "Relleno", Abajo, Vector2.zero, new Vector2(ancho, 0.5f), new Color(1f, 0.24f, 0.35f, 0.25f), capa, orden);
        for (int i = 0; i < 4; i++)
            m.lados[i] = Marca(go.transform, "L" + i, Abajo, Vector2.zero, Vector2.one, JefeFx.Rojo, capa, orden + 1);
        return m;
    }

    void Update()
    {
        if (Time.time >= fin) { Destroy(gameObject); return; }
        float k = (Time.time - inicio) / (fin - inicio);
        float a = ancho * Mathf.Lerp(1.6f, 1f, k);
        float h = 0.5f + (1f - k) * 4f;
        bool on = (int)(Time.time * (10f + 20f * k)) % 2 == 0;
        Color c = on ? JefeFx.Rojo : Color.white;
        relleno.color = new Color(1f, 0.24f, 0.35f, 0.15f + 0.25f * k);
        relleno.transform.localScale = new Vector3(ancho, 0.5f, 1f);
        // cuatro tiras que se cierran sobre el punto de caída
        SetLado(lados[0], new Vector2(-a / 2f, 0f), new Vector2(0.12f, h), c);
        SetLado(lados[1], new Vector2(a / 2f, 0f), new Vector2(0.12f, h), c);
        SetLado(lados[2], new Vector2(0f, h), new Vector2(a, 0.12f), c);
        SetLado(lados[3], new Vector2(0f, 0f), new Vector2(a, 0.12f), c);
    }

    void SetLado(SpriteRenderer r, Vector2 pos, Vector2 tam, Color c)
    {
        r.transform.localPosition = pos;
        r.transform.localScale = new Vector3(tam.x, tam.y, 1f);
        r.color = c;
    }
}
