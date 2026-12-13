using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Jefe final: el virus-ojo con tentáculos.
// Bit lo aturde con la descarga (baja al piso) y Byte lo golpea mientras está aturdido.
// Fase 1: disparos glitch y tentáculos. Fase 2: invoca bichos. Fase 3: ráfaga circular y más tentáculos.
[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class JefeFinal : Enemigo
{
    [Header("Sprites")]
    public Sprite[] reposo;       // jefe_reposo (4)
    public Sprite[] ataque;       // jefe_ataque (4)
    public Sprite[] morir;        // jefe_morir (5)
    public Sprite[] bala;         // jefe_bala (2)
    public Sprite[] tentaculo;    // jefe_tentaculo (4)
    public Sprite[] glitch;       // jefe_glitch (8): reposo de las fases 2 y 3
    public Sprite[] glitchAtaque; // jefe_glitch_ataque (4)
    public Sprite[] disolver;     // jefe_disolver (4): para desaparecer y reaparecer
    public float fpsReposo = 5f;

    [Header("Arena")]
    public float minX = 103f;
    public float maxX = 115f;
    public float inicioX = 102f;      // la pelea empieza cuando los dos pasan de aquí
    public float alturaVuelo = 1f;    // altura de los pies del jefe cuando flota
    public float sueloY = 0f;
    public float velocidadVuelo = 2.4f;
    protected override bool RenovarAturdimiento => false;   // el jefe no se queda aturdido eternamente
    public GameObject puertaArena;    // reja que se cierra al empezar (empieza desactivada)
    public GameObject portal;         // aparece cuando muere (empieza desactivado)
    public GameObject bugPrefab;

    [Header("Ataques")]
    public float pausaBase = 2.4f;
    public float velocidadBala = 6.5f;
    [Tooltip("Si está apagado, tocar al jefe no hace daño; solo hieren sus disparos y tentáculos")]
    public bool daniaAlContacto = false;

    SpriteRenderer sr;
    Rigidbody2D rb;
    BoxCollider2D col;
    bool activo, atacando, eraAturdido, cambiandoFase;
    bool externo;                 // un ataque (teletransporte) mueve al jefe por su cuenta
    float alertaHasta;
    Color alertaColor = Color.white;
    Vector3 sacudida;

    // cámara de la pelea: se centra entre los jugadores y el jefe para que todo se vea en una arena más ancha que la pantalla
    CameraFollowTwo cam;
    Vector2 camMinOriginal, camMaxOriginal;
    public float camMinX = 108f;
    public float camMaxX = 117f;
    float recorrido;
    float proximaBusqueda;
    Coroutine rutina;

    // barra de vida
    GameObject barra;
    RectTransform relleno;
    const float AnchoBarra = 640f;

    const int VidaJefe = 20;
    protected override int DescargasParaAturdir => 2;   // necesita dos chispas de Bit para aturdirse
    bool golpeBit, golpeByte;   // golpes recibidos durante el aturdimiento actual

    // Animator (Animaciones/Jefe/JefeAnimator): el parámetro Estado elige el clip
    Animator animator;
    bool usaAnim;
    static readonly int pEstado = Animator.StringToHash("Estado");
    // 0 Reposo, 1 Ataque, 2 Aturdido, 3 Glitch, 4 GlitchAtaque, 5 GlitchAturdido, 6 Caida, 7 DisolverSalir, 8 DisolverEntrar, 9 Morir
    void Est(int n) { animator.SetInteger(pEstado, n); }

    protected override void Awake()
    {
        vidaMax = Mathf.Max(vidaMax, VidaJefe);
        base.Awake();
        tiempoAturdido = 4.5f;
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        usaAnim = animator != null && animator.runtimeAnimatorController != null;
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
        // empieza a mitad de la arena
        recorrido = 0.5f * (maxX - minX) / Mathf.Max(0.1f, velocidadVuelo);
    }

    int Fase()
    {
        float f = (float)vida / vidaMax;
        if (f > 0.66f) return 1;
        if (f > 0.33f) return 2;
        return 3;
    }

    protected override int Puntos => 2000;

    // ───────── Ciclo principal ─────────
    void Update()
    {
        transform.position -= sacudida;
        sacudida = Vector3.zero;
        if (Muerto) return;

        if (!activo)
        {
            Flotar(false);
            if (usaAnim) Est(0);
            else sr.sprite = reposo[(int)(Time.time * fpsReposo) % reposo.Length];
            if (Time.time >= proximaBusqueda)
            {
                proximaBusqueda = Time.time + 0.25f;
                if (AmbosAdentro()) Empezar();
            }
            return;
        }

        bool aturdido = Aturdido;
        if (!aturdido) { golpeBit = false; golpeByte = false; }
        if (aturdido && !eraAturdido)
        {
            eraAturdido = true;
            Interrumpir();
        }
        else if (!aturdido && eraAturdido)
        {
            eraAturdido = false;
            if (!cambiandoFase) rutina = StartCoroutine(Rutina());
        }

        if (!externo)
        {
            Flotar(aturdido);
            Animar(aturdido);
        }
        ControlarCamara();
        // la barra no se ve sobre las pantallas de "sistema caído" ni en pausa
        if (barra != null) barra.SetActive(Time.timeScale > 0f && (ControlNivel.Instancia == null || ControlNivel.Instancia.vidas > 0));
        if (barra != null) relleno.sizeDelta = new Vector2(AnchoBarra * Mathf.Clamp01((float)vida / vidaMax), relleno.sizeDelta.y);
    }

    void LateUpdate()
    {
        if (Muerto || !activo || externo) return;
        float amp = 0f;
        if (Time.time < alertaHasta) amp = 0.07f;
        else if (Glitch() && !Aturdido && (int)(Time.time * 9f) % 6 == 0) amp = 0.05f;
        if (amp <= 0f) return;
        sacudida = new Vector3(Random.Range(-amp, amp), Random.Range(-amp, amp) * 0.5f, 0f);
        transform.position += sacudida;
    }

    void ControlarCamara()
    {
        if (cam == null) return;
        var js = FindObjectsByType<PlayerController2D>();
        float a = transform.position.x, b = transform.position.x;
        foreach (var j in js)
        {
            a = Mathf.Min(a, j.transform.position.x);
            b = Mathf.Max(b, j.transform.position.x);
        }
        float x = Mathf.Clamp((a + b) * 0.5f, camMinX, camMaxX);
        cam.minPosition = new Vector2(x, camMinOriginal.y);
        cam.maxPosition = new Vector2(x, camMaxOriginal.y);
    }

    void SoltarCamara()
    {
        if (cam == null) return;
        cam.minPosition = camMinOriginal;
        cam.maxPosition = camMaxOriginal;
        cam = null;
    }

    // En las fases 2 y 3 el jefe se ve "glitcheado"
    bool Glitch()
    {
        return Fase() >= 2 && glitch != null && glitch.Length > 0;
    }

    // Aviso de ataque: el jefe parpadea de color, tiembla y muestra un "!" sobre la cabeza
    void Alerta(float duracion, Color color)
    {
        alertaHasta = Time.time + duracion;
        alertaColor = color;
        AvisoSigno.Crear(transform, transform.position + Vector3.up * 3.9f, duracion, color, sr.sortingLayerID, sr.sortingOrder + 5);
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.boton);
    }

    bool AmbosAdentro()
    {
        var js = FindObjectsByType<PlayerController2D>();
        if (js.Length < 2) return false;
        // cuenta el cuerpo completo (Byte es ancho): la reja se cierra en inicioX y no debe atraparlo
        foreach (var j in js)
        {
            var c = j.GetComponent<Collider2D>();
            float borde = c != null ? c.bounds.min.x : j.transform.position.x;
            if (borde < inicioX - 0.02f) return false;
        }
        return true;
    }

    void Flotar(bool aturdido)
    {
        Vector3 p = transform.position;
        float yObj;
        float vy;
        if (aturdido)
        {
            yObj = sueloY;
            vy = 9f;
        }
        else
        {
            yObj = alturaVuelo + 0.25f * Mathf.Sin(Time.time * 2f);
            vy = 4f;
            if (activo)
            {
                recorrido += Time.deltaTime * (1f + 0.3f * (Fase() - 1));
                float t = Mathf.PingPong(recorrido * velocidadVuelo / Mathf.Max(0.1f, maxX - minX), 1f);
                // se acerca a la ruta con velocidad limitada: nunca da saltos
                p.x = Mathf.MoveTowards(p.x, Mathf.Lerp(minX, maxX, t), (3f * velocidadVuelo + 4f) * Time.deltaTime);
            }
        }
        p.y = Mathf.MoveTowards(p.y, yObj, vy * Time.deltaTime);
        transform.position = p;
    }

    void Animar(bool aturdido)
    {
        bool gl = Glitch();
        bool atqGl = gl && glitchAtaque != null && glitchAtaque.Length > 0;
        var rep = gl ? glitch : reposo;
        var atq = atqGl ? glitchAtaque : ataque;
        if (aturdido)
        {
            if (usaAnim) Est(atqGl ? 5 : 2);
            else sr.sprite = atq[Mathf.Min(2, atq.Length - 1)];
            sr.color = (int)(Time.time * 10f) % 2 == 0 ? new Color(1f, 0.94f, 0.6f) : Color.white;
            return;
        }
        if (!cambiandoFase) sr.color = ColorBase(gl);
        if (usaAnim)
        {
            Est(atacando ? (atqGl ? 4 : 1) : (gl ? 3 : 0));
            return;
        }
        if (atacando) sr.sprite = atq[(int)(Time.time * 8f) % atq.Length];
        else if (gl)
        {
            int i = (int)(Time.time * 12f);
            if (i % 7 == 0) i += 3; // saltos raros, como una señal que falla
            sr.sprite = rep[i % rep.Length];
        }
        else sr.sprite = rep[(int)(Time.time * fpsReposo) % rep.Length];
    }

    Color ColorBase(bool gl)
    {
        if (Time.time < alertaHasta)
            return (int)(Time.time * 14f) % 2 == 0 ? alertaColor : Color.white;
        if (gl)
        {
            int k = (int)(Time.time * 10f) % 9;
            if (k == 0) return new Color(0.6f, 1f, 0.9f);
            if (k == 4) return new Color(1f, 0.7f, 0.95f);
        }
        return Color.white;
    }

    void Empezar()
    {
        activo = true;
        // el vuelo arranca desde donde está el jefe (no desde el centro de la arena) para que no se teletransporte
        float t0 = Mathf.Clamp01((transform.position.x - minX) / Mathf.Max(0.1f, maxX - minX));
        recorrido = t0 * (maxX - minX) / Mathf.Max(0.1f, velocidadVuelo);
        if (puertaArena != null)
        {
            puertaArena.SetActive(true);
            var d = puertaArena.GetComponent<Door>();
            if (d != null) d.Cerrar();     // la reja del acertijo binario se cierra detrás de los jugadores
        }

        // la reja se cierra: si alguien muere, que reaparezca dentro de la arena y no afuera
        foreach (var j in FindObjectsByType<PlayerController2D>())
            j.checkpoint = new Vector2(inicioX + (j.isHeavy ? 2.2f : 1f), sueloY + 0.05f);
        CrearBarra();
        Sonidos.Instancia?.CambiarMusica(Sonidos.Instancia.musicaJefe1);
        cam = FindAnyObjectByType<CameraFollowTwo>();
        if (cam != null) { camMinOriginal = cam.minPosition; camMaxOriginal = cam.maxPosition; }
        rutina = StartCoroutine(Rutina());
    }

    void Interrumpir()
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = null;
        atacando = false;
        if (externo)
        {
            externo = false;
            col.enabled = true;
            sr.enabled = true;
        }
    }

    // ───────── Ataques ─────────
    IEnumerator Rutina()
    {
        yield return Esperar(1.2f);
        int anterior = -1;
        while (!Muerto)
        {
            int fase = Fase();
            var opciones = new List<int> { 0, 1 };
            if (fase >= 2) opciones.AddRange(new[] { 2, 4, 5, 6 });
            if (fase >= 3) opciones.Add(3);
            int elegido = opciones[Random.Range(0, opciones.Count)];
            if (elegido == anterior) elegido = opciones[(opciones.IndexOf(elegido) + 1) % opciones.Count];
            anterior = elegido;
            yield return Ejecutar(elegido, fase);
            yield return Esperar(Mathf.Max(1f, pausaBase - 0.5f * (fase - 1)));
        }
    }

    // 0 abanico, 1 tentáculos, 2 bichos, 3 círculo, 4 suelo corrupto, 5 cables fantasma, 6 teletransporte
    IEnumerator Ejecutar(int id, int fase)
    {
        switch (id)
        {
            case 0: return AtaqueGlitch(fase);
            case 1: return AtaqueTentaculos(fase);
            case 2: return AtaqueBichos();
            case 3: return AtaqueCircular();
            case 4: return AtaqueSuelo(fase);
            case 5: return AtaqueCables(fase);
            default: return AtaqueTeletransporte(fase);
        }
    }

    IEnumerator Esperar(float segundos)
    {
        float fin = Time.time + segundos;
        while (Time.time < fin) yield return null;
    }

    // Disparo en abanico hacia el jugador más cercano (con líneas que avisan a dónde irán las balas)
    IEnumerator AtaqueGlitch(int fase)
    {
        atacando = true;
        var objetivo = JugadorCercano();
        float[] angulos = null;
        Vector2 desde = (Vector2)transform.position + Vector2.up * 2f;
        if (objetivo != null)
        {
            int n = fase == 1 ? 3 : (fase == 2 ? 4 : 5);
            Vector2 hacia = (Vector2)objetivo.position + Vector2.up * 0.9f - desde;
            float ang0 = Mathf.Atan2(hacia.y, hacia.x) * Mathf.Rad2Deg;
            angulos = new float[n];
            for (int i = 0; i < n; i++)
            {
                angulos[i] = (ang0 + (i - (n - 1) / 2f) * 14f) * Mathf.Deg2Rad;
                LineaAviso.Crear(desde, new Vector2(Mathf.Cos(angulos[i]), Mathf.Sin(angulos[i])), 9f, 0.85f,
                    JefeFx.Rojo, sr.sortingLayerID, sr.sortingOrder - 1);
            }
        }
        Alerta(0.9f, JefeFx.Rojo);
        yield return Esperar(0.9f);
        if (angulos != null)
        {
            desde = (Vector2)transform.position + Vector2.up * 2f;
            foreach (var a in angulos) CrearBala(desde, new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
        }
        yield return Esperar(0.4f);
        atacando = false;
    }

    // Tentáculos que salen del piso debajo de cada jugador
    IEnumerator AtaqueTentaculos(int fase)
    {
        atacando = true;
        Alerta(0.5f, new Color(1f, 0.85f, 0.2f));
        yield return Esperar(0.6f);
        var xs = new List<float>();
        foreach (var j in FindObjectsByType<PlayerController2D>())
            xs.Add(Mathf.Clamp(j.transform.position.x, minX - 1f, maxX + 1f));
        int extras = fase - 1;
        for (int i = 0; i < extras; i++)
        {
            float x = Random.Range(minX - 1f, maxX + 1f);
            bool lejos = true;
            foreach (var otro in xs) if (Mathf.Abs(otro - x) < 2f) lejos = false;
            if (lejos) xs.Add(x);
        }
        float aviso = Mathf.Max(0.6f, 1.05f - 0.15f * (fase - 1));
        foreach (var x in xs) CrearTentaculo(x, aviso);
        yield return Esperar(0.5f);
        atacando = false;
    }

    // Invoca bichos a los lados de la arena (máximo 3 vivos)
    IEnumerator AtaqueBichos()
    {
        atacando = true;
        Alerta(0.6f, new Color(0.45f, 1f, 0.5f));
        yield return Esperar(0.6f);
        if (bugPrefab != null && BichosEnArena() < 3)
        {
            Instantiate(bugPrefab, new Vector3(minX + 0.5f, sueloY, 0f), Quaternion.identity);
            Instantiate(bugPrefab, new Vector3(maxX - 0.5f, sueloY, 0f), Quaternion.identity);
            Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
        }
        yield return Esperar(0.6f);
        atacando = false;
    }

    // solo cuenta los bichos de la arena (el resto del nivel tiene los suyos)
    int BichosEnArena()
    {
        int n = 0;
        foreach (var b in FindObjectsByType<Bug>())
            if (b.transform.position.x >= inicioX) n++;
        return n;
    }

    // Ráfaga en círculo (dos anillos). Antes de cada anillo se ven los rayos por donde saldrán.
    IEnumerator AtaqueCircular()
    {
        atacando = true;
        Alerta(0.8f, JefeFx.Rojo);
        for (int anillo = 0; anillo < 2; anillo++)
        {
            float giro = anillo * 22.5f;
            Vector2 desde = (Vector2)transform.position + Vector2.up * 2f;
            for (int i = 0; i < 8; i++)
            {
                float a = (giro + i * 45f) * Mathf.Deg2Rad;
                LineaAviso.Crear(desde, new Vector2(Mathf.Cos(a), Mathf.Sin(a)), 6f, anillo == 0 ? 0.8f : 0.5f,
                    JefeFx.Rojo, sr.sortingLayerID, sr.sortingOrder - 1);
            }
            yield return Esperar(anillo == 0 ? 0.8f : 0.5f);
            desde = (Vector2)transform.position + Vector2.up * 2f;
            for (int i = 0; i < 8; i++)
            {
                float a = (giro + i * 45f) * Mathf.Deg2Rad;
                CrearBala(desde, new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            }
            Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
        }
        yield return Esperar(0.3f);
        atacando = false;
    }

    // ── Ataques glitch (fases 2 y 3) ──

    List<PlayerController2D> Jugadores()
    {
        return new List<PlayerController2D>(FindObjectsByType<PlayerController2D>());
    }

    // Zona del piso que se corrompe: obliga a separarse y a moverse
    IEnumerator AtaqueSuelo(int fase)
    {
        atacando = true;
        Alerta(0.7f, JefeFx.Magenta);
        yield return Esperar(0.5f);
        var js = Jugadores();
        float x;
        if (js.Count >= 2 && Mathf.Abs(js[0].transform.position.x - js[1].transform.position.x) < 4f)
            x = (js[0].transform.position.x + js[1].transform.position.x) * 0.5f;
        else if (js.Count > 0)
            x = js[Random.Range(0, js.Count)].transform.position.x;
        else
            x = (minX + maxX) * 0.5f;
        float ancho = fase >= 3 ? 7f : 6f;
        x = Mathf.Clamp(x, minX + ancho * 0.4f, maxX - ancho * 0.4f);
        float aviso = fase >= 3 ? 1.0f : 1.2f;
        CrearSuelo(x, ancho, aviso);
        if (fase >= 3)
        {
            float x2 = x < (minX + maxX) * 0.5f ? Mathf.Min(maxX - 1.5f, x + 8f) : Mathf.Max(minX + 1.5f, x - 8f);
            CrearSuelo(x2, 4f, aviso);
        }
        yield return Esperar(aviso + 0.6f);
        atacando = false;
    }

    void CrearSuelo(float x, float ancho, float aviso)
    {
        SueloCorrupto.Crear(x, sueloY, ancho, aviso, 2.4f, sr.sortingLayerID, sr.sortingOrder - 3);
        AvisoSigno.Crear(null, new Vector3(x, sueloY + 1.0f, 0f), aviso, JefeFx.Magenta, sr.sortingLayerID, sr.sortingOrder + 5, 1.6f);
    }

    // Cables que brotan del piso: solo los magenta son reales, los turquesa son falsos
    IEnumerator AtaqueCables(int fase)
    {
        atacando = true;
        Alerta(0.7f, JefeFx.Cian);
        yield return Esperar(0.5f);
        int n = Mathf.Max(5, Mathf.RoundToInt((maxX - minX) / 2.8f)) + (fase >= 3 ? 1 : 0);
        var xs = new float[n];
        var reales = new bool[n];
        for (int i = 0; i < n; i++)
            xs[i] = Mathf.Lerp(minX, maxX, i / (float)(n - 1)) + (i > 0 && i < n - 1 ? Random.Range(-0.5f, 0.5f) : 0f);
        // un cable real bajo cada jugador, y otros cada tantos
        foreach (var j in Jugadores())
        {
            int mejor = 0;
            for (int i = 1; i < n; i++)
                if (Mathf.Abs(xs[i] - j.transform.position.x) < Mathf.Abs(xs[mejor] - j.transform.position.x)) mejor = i;
            reales[mejor] = true;
        }
        for (int i = 0; i < n; i += 3) reales[i] = reales[i] || Random.value < 0.6f;
        float aviso = fase >= 3 ? 1.0f : 1.25f;
        for (int i = 0; i < n; i++)
            CableFantasma.Crear(xs[i], sueloY, reales[i], aviso, sr.sortingLayerID, sr.sortingOrder - 2);
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.nodo);
        yield return Esperar(aviso + 0.9f);
        atacando = false;
    }

    // Desaparece, marca en el piso dónde va a caer, reaparece arriba y se estrella. Después queda aturdido.
    IEnumerator AtaqueTeletransporte(int fase)
    {
        atacando = true;
        Alerta(0.6f, JefeFx.Magenta);
        yield return Esperar(0.6f);

        externo = true;
        col.enabled = false;
        yield return Disolver(true);
        sr.enabled = false;

        var js = Jugadores();
        float x = js.Count > 0 ? js[Random.Range(0, js.Count)].transform.position.x : (minX + maxX) * 0.5f;
        x = Mathf.Clamp(x, minX + 0.5f, maxX - 0.5f);
        float aviso = fase >= 3 ? 1.0f : 1.3f;
        MarcaCaida.Crear(x, sueloY, 3.4f, aviso, sr.sortingLayerID, sr.sortingOrder - 3);
        AvisoSigno.Crear(null, new Vector3(x, sueloY + 1.4f, 0f), aviso, JefeFx.Rojo, sr.sortingLayerID, sr.sortingOrder + 5, 1.8f);
        yield return Esperar(aviso);

        // reaparece arriba y cae
        transform.position = new Vector3(x, sueloY + 9f, 0f);
        sr.enabled = true;
        sr.color = Color.white;
        yield return Disolver(false);
        col.enabled = true;
        if (usaAnim) Est(6);
        else sr.sprite = (ataque != null && ataque.Length > 0) ? ataque[Mathf.Min(1, ataque.Length - 1)] : sr.sprite;
        while (transform.position.y > sueloY + 0.02f)
        {
            Vector3 p = transform.position;
            p.y = Mathf.MoveTowards(p.y, sueloY, 28f * Time.deltaTime);
            transform.position = p;
            yield return null;
        }

        // impacto
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.aplastar);
        foreach (var j in Jugadores())
        {
            var c = j.GetComponent<Collider2D>();
            if (c != null && Mathf.Abs(j.transform.position.x - x) < 1.7f && j.transform.position.y < sueloY + 2.5f)
                JefeFx.Herir(c);
        }
        float vel = fase >= 3 ? 7.5f : 6.2f;
        OndaSuelo.Crear(x - 1.1f, sueloY, -1f, vel, minX - 5f, maxX + 5f, sr.sortingLayerID, sr.sortingOrder + 1);
        OndaSuelo.Crear(x + 1.1f, sueloY, 1f, vel, minX - 5f, maxX + 5f, sr.sortingLayerID, sr.sortingOrder + 1);

        // ventana de daño: queda tirado en el piso
        externo = false;
        atacando = false;
        Aturdir(3.6f);
        yield break;
    }

    // Desaparece o reaparece con el sprite que se deshace en píxeles
    IEnumerator Disolver(bool salir)
    {
        if (disolver == null || disolver.Length == 0) yield break;
        if (usaAnim)
        {
            Est(salir ? 7 : 8);
            yield return Esperar(0.07f * disolver.Length);
            yield break;
        }
        for (int k = 0; k < disolver.Length; k++)
        {
            int i = salir ? k : disolver.Length - 1 - k;
            sr.sprite = disolver[i];
            yield return Esperar(0.07f);
        }
    }

    Transform JugadorCercano()
    {
        Transform mejor = null;
        float mejorDist = float.MaxValue;
        foreach (var j in FindObjectsByType<PlayerController2D>())
        {
            float d = Vector2.Distance(j.transform.position, transform.position);
            if (d < mejorDist) { mejorDist = d; mejor = j.transform; }
        }
        return mejor;
    }

    void CrearBala(Vector2 pos, Vector2 dir)
    {
        var go = new GameObject("BalaJefe");
        go.transform.position = pos;
        var s = go.AddComponent<SpriteRenderer>();
        s.sortingLayerID = sr.sortingLayerID;
        s.sortingOrder = sr.sortingOrder + 1;
        if (bala != null && bala.Length > 0) s.sprite = bala[0];
        var b = go.AddComponent<Rigidbody2D>();
        b.bodyType = RigidbodyType2D.Kinematic;
        var c = go.AddComponent<CircleCollider2D>();
        c.isTrigger = true;
        c.radius = 0.3f;
        go.AddComponent<SpywareBala>().Iniciar(dir, velocidadBala, bala);
    }

    void CrearTentaculo(float x, float aviso)
    {
        var go = new GameObject("TentaculoJefe");
        go.transform.position = new Vector3(x, sueloY, 0f);
        go.AddComponent<TentaculoGlitch>().Iniciar(tentaculo, aviso, sr.sortingLayerID, sr.sortingOrder + 2);
    }

    // Se despierta en cuanto recibe al menos un golpe de cada personaje
    protected override void AlRecibirGolpe(bool porBit)
    {
        if (Muerto || cambiandoFase) return;
        if (porBit) golpeBit = true; else golpeByte = true;
        if (golpeBit && golpeByte)
        {
            golpeBit = false; golpeByte = false;
            CancelarAturdimiento();
        }
    }

    // ───────── Daño, fases y muerte ─────────
    protected override void Danar(int cantidad)
    {
        int antes = Fase();
        base.Danar(cantidad);
        if (Muerto) return;
        StartCoroutine(Destello());
        if (Fase() > antes) StartCoroutine(CambioDeFase());
        if (antes < 2 && Fase() >= 2) Sonidos.Instancia?.CambiarMusica(Sonidos.Instancia.musicaJefe2);
    }

    IEnumerator Destello()
    {
        for (int i = 0; i < 4; i++)
        {
            sr.color = i % 2 == 0 ? new Color(1f, 0.3f, 0.3f) : Color.white;
            yield return new WaitForSeconds(0.06f);
        }
        sr.color = Color.white;
    }

    // Se enfurece: se recupera al instante y suelta una ráfaga
    IEnumerator CambioDeFase()
    {
        cambiandoFase = true;
        Interrumpir();
        CancelarAturdimiento();
        eraAturdido = false;
        atacando = true;
        sr.color = new Color(1f, 0.5f, 0.5f);
        if (Fase() == 2 && disolver != null && disolver.Length > 0)
        {
            // se "corrompe" al pasar a la fase glitch
            externo = true;
            yield return Disolver(true);
            yield return Disolver(false);
            externo = false;
        }
        yield return Esperar(0.5f);
        Vector2 desde = (Vector2)transform.position + Vector2.up * 2f;
        for (int i = 0; i < 12; i++)
        {
            float a = i * 30f * Mathf.Deg2Rad;
            CrearBala(desde, new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
        }
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.aplastar);
        yield return Esperar(0.6f);
        sr.color = Color.white;
        atacando = false;
        cambiandoFase = false;
        if (!Muerto && activo && !Aturdido) rutina = StartCoroutine(Rutina());
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!daniaAlContacto || Muerto || !activo || Aturdido) return;
        var p = other.GetComponent<PlayerController2D>();
        if (p == null) return;
        bool escudo = ControlNivel.Instancia != null && ControlNivel.Instancia.EscudoActivo;
        if (!escudo) p.Respawn();
    }

    protected override void Morir()
    {
        Muerto = true;
        activo = false;
        StopAllCoroutines();
        if (barra != null) Destroy(barra);
        Sonidos.Instancia?.MusicaDelNivel();     // la fanfarria de victoria suena hasta que entran al portal
        SoltarCamara();
        LimpiarArena();
        col.enabled = false;
        StartCoroutine(AnimarMuerte());
    }

    void LimpiarArena()
    {
        foreach (var b in FindObjectsByType<SpywareBala>()) Destroy(b.gameObject);
        foreach (var t in FindObjectsByType<TentaculoGlitch>()) Destroy(t.gameObject);
        foreach (var f in FindObjectsByType<JefeFx>()) Destroy(f.gameObject);
        foreach (var b in FindObjectsByType<Bug>())
            if (b.transform.position.x > minX - 3f) b.Aplastar();
    }

    IEnumerator AnimarMuerte()
    {
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.aplastar);
        Vector3 origen = transform.position;
        if (usaAnim) Est(9);
        foreach (var frame in morir)
        {
            if (!usaAnim) sr.sprite = frame;
            for (int i = 0; i < 6; i++)
            {
                transform.position = origen + new Vector3(Random.Range(-0.12f, 0.12f), 0f, 0f);
                yield return new WaitForSeconds(0.04f);
            }
        }
        transform.position = origen;

        if (puertaArena != null)
        {
            var d = puertaArena.GetComponent<Door>();
            if (d != null) d.Open();
        }
        if (portal != null) portal.SetActive(true);

        // se desvanece
        for (float t = 0f; t < 1f; t += Time.deltaTime * 1.5f)
        {
            sr.color = new Color(1f, 1f, 1f, 1f - t);
            yield return null;
        }
        Destroy(gameObject);
    }

    // ───────── Ayudas para probar desde el editor (BitByte → Prueba) ─────────
    public void Prueba_Empezar()
    {
        if (!activo && !Muerto) Empezar();
    }

    public void Prueba_Fase(int f)
    {
        vida = f <= 1 ? vidaMax : (f == 2 ? Mathf.FloorToInt(vidaMax * 0.58f) : Mathf.FloorToInt(vidaMax * 0.28f));
    }

    public void Prueba_Ataque(int id)
    {
        if (!activo || Muerto) return;
        Interrumpir();
        rutina = StartCoroutine(PruebaAtaque(id));
    }

    IEnumerator PruebaAtaque(int id)
    {
        yield return Ejecutar(id, Fase());
        yield return Esperar(1f);
        rutina = StartCoroutine(Rutina());
    }

    // ───────── Barra de vida ─────────
    void CrearBarra()
    {
        barra = new GameObject("BarraJefe");
        var canvas = barra.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
        var escalador = barra.AddComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        var borde = Rect("Borde", barra.transform, new Vector2(AnchoBarra + 12f, 34f), new Color(0.36f, 1f, 0.75f));
        borde.anchorMin = borde.anchorMax = new Vector2(0.5f, 1f);
        borde.pivot = new Vector2(0.5f, 1f);
        borde.anchoredPosition = new Vector2(0f, -78f);
        var fondo = Rect("Fondo", borde, new Vector2(AnchoBarra + 6f, 28f), new Color(0.08f, 0.06f, 0.12f));
        fondo.anchoredPosition = Vector2.zero;
        relleno = Rect("Vida", fondo, new Vector2(AnchoBarra, 22f), new Color(1f, 0.24f, 0.35f));
        relleno.anchorMin = relleno.anchorMax = new Vector2(0f, 0.5f);
        relleno.pivot = new Vector2(0f, 0.5f);
        relleno.anchoredPosition = new Vector2(3f, 0f);

        var hud = FindAnyObjectByType<MarcadorHUD>();
        var go = new GameObject("Nombre");
        go.transform.SetParent(barra.transform, false);
        var texto = go.AddComponent<TextMeshProUGUI>();
        if (hud != null && hud.textoFragmentos != null) texto.font = hud.textoFragmentos.font;
        texto.text = "VIRUS.EXE";
        texto.fontSize = 28;
        texto.color = Color.white;
        texto.alignment = TextAlignmentOptions.Center;
        var rt = texto.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(400f, 40f);
        rt.anchoredPosition = new Vector2(0f, -38f);
    }

    static RectTransform Rect(string nombre, Transform padre, Vector2 tam, Color color)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        var rt = img.rectTransform;
        rt.sizeDelta = tam;
        return rt;
    }
}
