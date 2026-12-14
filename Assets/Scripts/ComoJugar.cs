using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Pantalla "Cómo jugar": controles, habilidades, objetos, mecanismos y enemigos.
// Se arma completa desde código (ComoJugar.Abrir) y se usa desde el menú y desde la pausa.
public class ComoJugar : MonoBehaviour
{
    public static bool Activo { get; private set; }
    public static int FrameCierre = -1;

    System.Action alCerrar;
    // Estos campos se guardan en el prefab Resources/PantallaComoJugar
    [SerializeField] RectTransform contenido;
    [SerializeField] GameObject[] paginas;
    [SerializeField] BotonPixel[] tabs;
    [SerializeField] BotonPixel volver;
    int actual;
    float tCambio;
    GuiaAssets g;

    static readonly Color ColBit = new Color(1f, 0.78f, 0.2f);
    static readonly Color ColByte = new Color(0.62f, 0.54f, 0.95f);
    static readonly Color Panelito = new Color(0.07f, 0.05f, 0.13f);

    public static ComoJugar Abrir(System.Action alCerrar = null)
    {
        if (Activo) return null;

        // Versión hecha a mano en el editor: prefab Assets/Resources/PantallaComoJugar.prefab
        var plantilla = Resources.Load<GameObject>("PantallaComoJugar");
        if (plantilla != null)
        {
            PixelUI.AsegurarEventSystem();
            var go = Instantiate(plantilla);
            go.name = "ComoJugar";
            var cp = go.GetComponent<ComoJugar>();
            if (cp != null && cp.PrefabValido())
            {
                cp.alCerrar = alCerrar;
                cp.IniciarDesdePrefab();
                return cp;
            }
            Destroy(go);
        }

        // Respaldo: si no existe el prefab, la pantalla se arma completa desde código
        var canvas = PixelUI.CrearCanvas("ComoJugar", 300);
        var c = canvas.gameObject.AddComponent<ComoJugar>();
        c.alCerrar = alCerrar;
        c.Construir();
        return c;
    }

    bool musicaRegistrada;

    void OnDestroy()
    {
        Activo = false;
        if (musicaRegistrada) { musicaRegistrada = false; Sonidos.Instancia?.SalirInterfaz(); }
    }

    public void Cerrar()
    {
        FrameCierre = Time.frameCount;
        Activo = false;
        var cb = alCerrar;
        Destroy(gameObject);
        cb?.Invoke();
    }

    void Update()
    {
        AnimarPagina();
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame) { Cerrar(); return; }
        int n = paginas.Length;
        if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) Ir((actual + 1) % n);
        if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) Ir((actual - 1 + n) % n);
    }

    // La página nueva entra deslizándose y apareciendo (tiempo sin escala: funciona en pausa)
    void AnimarPagina()
    {
        if (paginas == null) return;
        float k = Mathf.Clamp01((Time.unscaledTime - tCambio) / 0.22f);
        float e = 1f - (1f - k) * (1f - k);
        var pg = paginas[actual];
        var rt = (RectTransform)pg.transform;
        rt.anchoredPosition = new Vector2((1f - e) * 60f * dirCambio, 0f);
        var cg = pg.GetComponent<CanvasGroup>();
        if (cg != null) cg.alpha = e;
    }

    int dirCambio = 1;

    void Ir(int i)
    {
        if (paginas != null && i != actual) dirCambio = i > actual ? 1 : -1;
        tCambio = Time.unscaledTime;
        actual = i;
        for (int k = 0; k < paginas.Length; k++)
        {
            paginas[k].SetActive(k == i);
            tabs[k].Seleccionar(k == i);
        }
    }

    // ───────── Estructura ─────────

    bool PrefabValido()
    {
        if (contenido == null || volver == null || paginas == null || tabs == null) return false;
        if (paginas.Length == 0 || paginas.Length != tabs.Length) return false;
        foreach (var p in paginas) if (p == null) return false;
        foreach (var t in tabs) if (t == null) return false;
        return true;
    }

    // Los botones del prefab no traen sus acciones (no se guardan en el prefab): se conectan aquí.
    void IniciarDesdePrefab()
    {
        Activo = true;
        musicaRegistrada = true;
        Sonidos.Instancia?.EntrarInterfaz();
        for (int i = 0; i < tabs.Length; i++)
        {
            int idx = i;
            tabs[i].alClick = () => Ir(idx);
            Conectar(tabs[i]);
        }
        volver.alClick = Cerrar;
        Conectar(volver);
        Ir(0);
    }

    static void Conectar(BotonPixel b)
    {
        var btn = b.GetComponent<Button>();
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => b.alClick?.Invoke());
    }

    void Construir()
    {
        Activo = true;
        musicaRegistrada = true;
        Sonidos.Instancia?.EntrarInterfaz();
        ConstruirEstructura();
    }

    // Arma todos los objetos de la pantalla. Lo usa el generador del prefab (Assets/Editor/CrearPrefabComoJugar.cs)
    // y el respaldo por código.
    public void ConstruirEstructura()
    {
        g = GuiaAssets.Cargar();
        var raiz = transform;

        var cortina = PixelUI.Rect("Cortina", raiz, Vector2.zero, Vector2.zero);
        PixelUI.Estirar(cortina);
        var ci = cortina.gameObject.AddComponent<Image>();
        ci.color = new Color(0.04f, 0.03f, 0.09f, 1f);
        PixelUI.FondoCircuito(raiz, new Color(1f, 1f, 1f, 0.35f));

        PixelUI.Panel(raiz, "Marco", Vector2.zero, new Vector2(1840f, 1010f), PixelUI.Cian,
            new Color(0.06f, 0.05f, 0.12f, 0.92f), 4f, 2);
        var titulo = PixelUI.Texto(raiz, "COMO JUGAR", 52f, PixelUI.Cian, new Vector2(0f, 440f), new Vector2(1400f, 64f));
        titulo.gameObject.AddComponent<FlotarUI>().amplitud = 4f;
        var onda = titulo.gameObject.AddComponent<ColorOnda>();
        onda.texto = titulo;
        onda.a = PixelUI.Cian;
        onda.b = new Color(0.85f, 1f, 1f);

        string[] nombres = { "CONTROLES", "HABILIDADES", "OBJETOS", "MECANISMOS", "ENEMIGOS" };
        tabs = new BotonPixel[nombres.Length];
        for (int i = 0; i < nombres.Length; i++)
        {
            int idx = i;
            tabs[i] = PixelUI.Boton(raiz, nombres[i], new Vector2(-680f + 340f * i, 362f), new Vector2(330f, 56f), 18f,
                () => Ir(idx));
        }

        contenido = PixelUI.Panel(raiz, "Contenido", new Vector2(0f, -8f), new Vector2(1760f, 640f), PixelUI.Morado,
            new Color(0.04f, 0.03f, 0.09f), 3f, 2).rectTransform;

        volver = PixelUI.Boton(raiz, "VOLVER", new Vector2(0f, -400f), new Vector2(300f, 64f), 22f, Cerrar);

        paginas = new[]
        {
            PaginaControles(), PaginaHabilidades(), PaginaObjetos(), PaginaMecanismos(), PaginaEnemigos()
        };
        Ir(0);
    }

    RectTransform NuevaPagina(string nombre)
    {
        var rt = PixelUI.Rect(nombre, contenido, Vector2.zero, Vector2.zero);
        PixelUI.Estirar(rt);
        rt.gameObject.AddComponent<CanvasGroup>();
        return rt;
    }

    // ───────── Piezas comunes ─────────

    RectTransform Tarjeta(Transform pag, float x, float y, float ancho, float alto, Color borde)
    {
        return PixelUI.Panel(pag, "Tarjeta", new Vector2(x, y), new Vector2(ancho, alto), borde, Panelito, 3f, 2).rectTransform;
    }

    void Separador(Transform padre, float y, float ancho, Color c)
    {
        var rt = PixelUI.Rect("Linea", padre, new Vector2(0f, y), new Vector2(ancho, 4f));
        var im = rt.gameObject.AddComponent<Image>();
        im.color = c;
        im.raycastTarget = false;
    }

    void Encabezado(Transform col, string texto, float y, float ancho)
    {
        PixelUI.Texto(col, texto, 22f, PixelUI.Cian, new Vector2(0f, y), new Vector2(ancho, 32f));
        Separador(col, y - 24f, ancho - 20f, PixelUI.Morado);
    }

    void Nota(Transform pag, string texto, float y)
    {
        PixelUI.Texto(pag, texto, 14f, PixelUI.Amarillo, new Vector2(0f, y), new Vector2(1700f, 24f));
    }

    // Icono en caja + título amarillo + descripción
    void Fila(Transform col, Sprite icono, string titulo, string desc, float y, float anchoCol,
        float caja = 96f, float alto = 100f)
    {
        float cx = -anchoCol / 2f + caja / 2f + 6f;
        PixelUI.Panel(col, "CajaIcono", new Vector2(cx, y), new Vector2(caja, caja), PixelUI.Morado, Panelito, 3f, 1);
        Icono(col, icono, new Vector2(cx, y), new Vector2(caja - 24f, caja - 24f), y * 0.013f + cx * 0.007f);
        float izq = -anchoCol / 2f + caja + 24f;
        float ancho = anchoCol - caja - 34f;
        PixelUI.Texto(col, "<size=120%><color=" + PixelUI.AmarilloHex + ">" + titulo + "</color></size>\n" + desc, 15f,
            Color.white, new Vector2(izq + ancho / 2f, y), new Vector2(ancho, alto), TextAlignmentOptions.MidlineLeft, true);
    }

    // Icono con cuadros de animación (si el sprite los tiene) y un vaivén suave
    Image Icono(Transform padre, Sprite sprite, Vector2 pos, Vector2 tam, float fase = 0f, float amplitud = 3f)
    {
        var img = PixelUI.Icono(padre, sprite, pos, tam);
        AnimIcono.Poner(img, g != null ? g.AnimDe(sprite) : null, 7f, amplitud, fase);
        return img;
    }

    void Cabecera(Transform card, Sprite sprite, string nombre, string sub, Color color, float yBase, float tamSprite)
    {
        Icono(card, sprite, new Vector2(-300f, yBase), new Vector2(tamSprite * 1.5f, tamSprite * 1.5f), yBase * 0.01f, 4f);
        PixelUI.Texto(card, nombre, 44f, color, new Vector2(70f, yBase + 22f), new Vector2(560f, 52f),
            TextAlignmentOptions.MidlineLeft);
        PixelUI.Texto(card, sub, 16f, PixelUI.Gris, new Vector2(70f, yBase - 26f), new Vector2(560f, 24f),
            TextAlignmentOptions.MidlineLeft);
    }

    void FilaControl(Transform card, float y, string desc, params string[] teclas)
    {
        var cont = PixelUI.Rect("Teclas", card, Vector2.zero, Vector2.zero);
        PixelUI.FilaTeclas(cont, -370f, y, teclas);
        var pr = cont.gameObject.AddComponent<PresionarTeclas>();
        pr.fase = -(y + 300f) * 0.0045f;
        pr.periodo = 2.2f;
        PixelUI.Texto(card, desc, 18f, Color.white, new Vector2(100f, y), new Vector2(560f, 70f),
            TextAlignmentOptions.MidlineLeft, true);
    }

    void Vineta(Transform card, float y, string texto, Color marca)
    {
        var rt = PixelUI.Rect("Marca", card, new Vector2(-372f, y + 26f), new Vector2(12f, 12f));
        var im = rt.gameObject.AddComponent<Image>();
        im.color = marca;
        im.raycastTarget = false;
        PixelUI.Texto(card, texto, 15f, Color.white, new Vector2(10f, y), new Vector2(740f, 82f),
            TextAlignmentOptions.TopLeft, true);
    }

    static string T(string titulo, string desc)
    {
        return "<size=120%><color=" + PixelUI.AmarilloHex + ">" + titulo + "</color></size>\n" + desc;
    }

    // ───────── Páginas ─────────

    GameObject PaginaControles()
    {
        var pag = NuevaPagina("Controles");

        var bit = Tarjeta(pag, -430f, 15f, 820f, 510f, ColBit);
        Cabecera(bit, g.bit, "BIT", "LA CHISPA - LIGERA", PixelUI.Amarillo, 170f, 100f);
        Separador(bit, 88f, 760f, PixelUI.Morado);
        FilaControl(bit, 30f, "Moverse a la izquierda y a la derecha", "A", "/", "D");
        FilaControl(bit, -50f, "Saltar", "W");
        FilaControl(bit, -130f, "Descarga: rayo que aturde a los enemigos", "F");
        FilaControl(bit, -210f, "Acción: activar nodos y subirse a Byte", "E");

        var by = Tarjeta(pag, 430f, 15f, 820f, 510f, ColByte);
        Cabecera(by, g.byteSpr, "BYTE", "EL GOLEM - PESADO", new Color(0.72f, 0.64f, 1f), 170f, 120f);
        Separador(by, 88f, 760f, PixelUI.Morado);
        FilaControl(by, 30f, "Moverse a la izquierda y a la derecha", "<", "/", ">");
        FilaControl(by, -50f, "Saltar", "^");
        FilaControl(by, -130f, "Golpe (Ctrl derecho): daña a enemigos aturdidos", "CTRL");
        FilaControl(by, -210f, "Acción (Shift derecho): lanzar a Bit", "SHIFT");

        Nota(pag, "ESC: PAUSA   -   LA CAMARA SE ALEJA SI SE SEPARAN   -   LOS DOS DEBEN ENTRAR AL PORTAL", -282f);
        return pag.gameObject;
    }

    GameObject PaginaHabilidades()
    {
        var pag = NuevaPagina("Habilidades");

        var bit = Tarjeta(pag, -430f, 15f, 820f, 510f, ColBit);
        Cabecera(bit, g.bit, "BIT", "LA CHISPA - LIGERA", PixelUI.Amarillo, 190f, 100f);
        Separador(bit, 122f, 760f, PixelUI.Morado);
        Vineta(bit, 62f, T("DESCARGA (F)", "Lanza un rayo hacia adelante. Aturde al gusano y al spyware (el jefe pide 2 chispas seguidas) y elimina bugs."), ColBit);
        Vineta(bit, -30f, T("NODOS (E)", "Activa los nodos que tiene cerca. En el acertijo binario también puede apagarlos."), ColBit);
        Vineta(bit, -122f, T("SUBIRSE A BYTE (E)", "Junto a Byte se monta en su cabeza. Byte puede lanzarlo para llegar alto."), ColBit);
        Vineta(bit, -214f, T("LIGERO", "Los ventiladores lo levantan. Cuidado: el agua lo elimina."), ColBit);

        var by = Tarjeta(pag, 430f, 15f, 820f, 510f, ColByte);
        Cabecera(by, g.byteSpr, "BYTE", "EL GOLEM - PESADO", new Color(0.72f, 0.64f, 1f), 190f, 110f);
        Separador(by, 122f, 760f, PixelUI.Morado);
        Vineta(by, 62f, T("GOLPE (CTRL DER.)", "Quita 2 de vida a los enemigos que Bit aturdió: elimina gusanos y bugs de un golpe."), ColByte);
        Vineta(by, -30f, T("APLASTAR", "Si cae encima de un bug, lo aplasta."), ColByte);
        Vineta(by, -122f, T("PESADO", "Activa las placas de peso, empuja cajas y rompe los pisos frágiles al caer."), ColByte);
        Vineta(by, -214f, T("LANZAR A BIT (SHIFT DER.)", "Con Bit en su cabeza lo lanza hacia adelante. Los ventiladores no lo levantan."), ColByte);

        Nota(pag, "TRABAJEN EN EQUIPO: CADA UNO PUEDE LO QUE EL OTRO NO", -282f);
        return pag.gameObject;
    }

    GameObject PaginaObjetos()
    {
        var pag = NuevaPagina("Objetos");
        const float ancho = 840f;

        var izq = PixelUI.Rect("ColIzq", pag, new Vector2(-430f, 0f), new Vector2(ancho, 600f));
        Encabezado(izq, "RECOGIBLES", 270f, ancho);
        Fila(izq, g.fragmento, "DISKETE", "Fragmento opcional. Junta los que puedas; el marcador muestra cuántos llevas.", 205f, ancho);
        Fila(izq, g.bateria, "BATERIA", "Recupera 1 corazón (máximo 3). Con las vidas llenas se queda donde está.", 97f, ancho);
        Fila(izq, g.vida, "VIDA EXTRA", "Agrega un 4.º corazón. Con 4 corazones se queda donde está.", -11f, ancho);
        Fila(izq, g.firewall, "FIREWALL", "Escudo por 8 segundos: te pones verde-agua y los enemigos no te hacen reaparecer.", -119f, ancho);
        Fila(izq, g.overclock, "OVERCLOCK", "Corres más rápido (x1.6) durante 8 segundos.", -227f, ancho);

        var der = PixelUI.Rect("ColDer", pag, new Vector2(430f, 0f), new Vector2(ancho, 600f));
        Encabezado(der, "EN EL NIVEL", 270f, ancho);
        Fila(der, g.nodoOn, "NODO", "Bit lo activa con E. Abre puertas y mueve elevadores.", 205f, ancho);
        Fila(der, g.placa, "PLACA DE PESO", "Se activa con el peso de Byte (o de una caja en el nivel 2).", 97f, ancho);
        Fila(der, g.caja, "CAJA", "Solo Byte puede empujarla, tocándola de lado.", -11f, ancho);
        Fila(der, g.nota, "NOTA", "Acércate para leer qué número pide la compuerta y cómo se escribe en binario.", -119f, ancho);
        Fila(der, g.portal, "PORTAL", "Bit y Byte deben entrar a la vez para terminar el nivel.", -227f, ancho);
        return pag.gameObject;
    }

    GameObject PaginaMecanismos()
    {
        var pag = NuevaPagina("Mecanismos");
        const float ancho = 840f;

        var izq = PixelUI.Rect("ColIzq", pag, new Vector2(-430f, 0f), new Vector2(ancho, 600f));
        Encabezado(izq, "TERRENO", 270f, ancho);
        Fila(izq, g.banda, "BANDA DE DATOS", "Te empuja en su dirección. En el aire conservas el empuje, no se cruza a saltitos.", 205f, ancho);
        Fila(izq, g.ventilador, "VENTILADOR", "Corriente de aire que levanta a Bit. Byte es demasiado pesado.", 97f, ancho);
        Fila(izq, g.pisoFragil, "PISO FRAGIL", "Se rompe cuando Byte le cae encima con fuerza. Caminar no basta.", -11f, ancho);
        Fila(izq, g.elevador, "ELEVADOR", "Sube cuando se activa un nodo.", -119f, ancho);
        Fila(izq, g.ram, "MEMORIA RAM", "Los bloques existen solo mientras la placa tenga peso encima.", -227f, ancho);

        var der = PixelUI.Rect("ColDer", pag, new Vector2(430f, 0f), new Vector2(ancho, 600f));
        Encabezado(der, "ACERTIJO BINARIO", 270f, ancho);
        Fila(der, g.reja, "COMPUERTA", "Pide un número. Cada nodo vale 8, 4, 2 o 1 y todos suman.", 205f, ancho, 80f, 84f);
        Fila(der, g.nodoOn, "NODOS", "Bit los enciende o apaga con E hasta que la suma sea el número.", 119f, ancho, 80f, 84f);
        Fila(der, g.nota, "NOTA Y PANEL", "La nota dice el número. El panel se queda fijo al resolverlo.", 33f, ancho, 80f, 84f);
        Fila(der, PixelUI.BanderaSprite(), "CHECKPOINT", "Al reaparecer vuelves al último que cruzaste. Cada vez pierdes 1 corazón.", -53f, ancho, 80f, 84f);

        var tituloEj = PixelUI.Texto(der, "EJEMPLO: 13 = 8 + 4 + 1", 16f, PixelUI.Amarillo, new Vector2(0f, -147f), new Vector2(ancho, 24f));
        var ej = PixelUI.Rect("EjemploBinario", der, Vector2.zero, Vector2.zero);
        int[] valores = { 8, 4, 2, 1 };
        var eb = ej.gameObject.AddComponent<EjemploBinario>();
        eb.celdas = new Image[4];
        eb.digitos = new TMP_Text[4];
        eb.spOn = PixelUI.PanelSprite(PixelUI.Cian, new Color(0.10f, 0.42f, 0.35f), 100f / 3f, 1);
        eb.spOff = PixelUI.PanelSprite(PixelUI.Morado, new Color(0.10f, 0.08f, 0.18f), 100f / 3f, 1);
        eb.colOff = PixelUI.Gris;
        eb.colTitulo = PixelUI.Amarillo;
        eb.titulo = tituloEj;
        for (int i = 0; i < 4; i++) CeldaBit(ej, new Vector2(-135f + 90f * i, -205f), valores[i], eb, i);
        return pag.gameObject;
    }

    void CeldaBit(Transform padre, Vector2 pos, int valor, EjemploBinario eb, int i)
    {
        var p = PixelUI.Panel(padre, "Celda", pos, new Vector2(64f, 64f), PixelUI.Morado,
            new Color(0.10f, 0.08f, 0.18f), 3f, 1);
        eb.celdas[i] = p;
        eb.digitos[i] = PixelUI.Texto(p.transform, "0", 28f, PixelUI.Gris, new Vector2(0f, 2f), new Vector2(64f, 48f));
        PixelUI.Texto(padre, valor.ToString(), 16f, PixelUI.Amarillo, pos + new Vector2(0f, -50f), new Vector2(64f, 22f));
    }

    GameObject PaginaEnemigos()
    {
        var pag = NuevaPagina("Enemigos");
        const float ancho = 840f;

        var izq = PixelUI.Rect("ColIzq", pag, new Vector2(-430f, 0f), new Vector2(ancho, 600f));
        Encabezado(izq, "ENEMIGOS", 270f, ancho);
        Fila(izq, g.bug, "BUG  (100 PTS)", "Patrulla de un lado a otro. Byte lo aplasta al caer encima; Bit o Byte lo eliminan con su ataque.", 195f, ancho, 108f, 116f);
        Fila(izq, g.gusano, "GUSANO  (200 PTS)", "Si te ve aparece un ! y te persigue de lejos, incluso un rato después de perderte de vista. No se aplasta: Bit lo aturde (F) y Byte lo elimina de un golpe.", 64f, ancho, 108f, 116f);
        Fila(izq, g.spyware, "SPYWARE  (300 PTS)", "Flota y dispara balas. Aguanta más: Bit lo aturde y cae al piso; luego Byte necesita 2 golpes.", -67f, ancho, 108f, 116f);
        Fila(izq, g.jefe, "VIRUS.EXE  (2000 PTS)", "Jefe del nivel 3 (20 de vida). Avisa con un ! antes de atacar. Bit necesita 2 chispas seguidas para aturdirlo; si recibe un golpe de Bit y otro de Byte, se levanta. Fase glitch: suelo corrupto y teletransporte.", -198f, ancho, 108f, 116f);

        var der = PixelUI.Rect("ColDer", pag, new Vector2(430f, 0f), new Vector2(ancho, 600f));
        Encabezado(der, "COMO VENCERLOS", 270f, ancho);
        var combo = Tarjeta(der, 0f, 150f, 800f, 190f, PixelUI.Cian);
        Icono(combo, g.bit, new Vector2(-340f, 0f), new Vector2(96f, 96f), 0f);
        PixelUI.Texto(combo, "<color=" + PixelUI.AmarilloHex + ">1. BIT ATURDE</color>\n(tecla F)", 15f, Color.white,
            new Vector2(-175f, 0f), new Vector2(210f, 90f), TextAlignmentOptions.MidlineLeft, true);
        PixelUI.TeclaFlecha(combo, 1, new Vector2(-10f, 0f));
        combo.Find("Flecha1").gameObject.AddComponent<Latido>().velocidad = 5f;
        Icono(combo, g.byteSpr, new Vector2(80f, 0f), new Vector2(96f, 96f), 1.4f);
        PixelUI.Texto(combo, "<color=" + PixelUI.AmarilloHex + ">2. BYTE GOLPEA</color>\n(Ctrl derecho)", 15f, Color.white,
            new Vector2(270f, 0f), new Vector2(250f, 90f), TextAlignmentOptions.MidlineLeft, true);

        Encabezado(der, "PELIGROS", 20f, ancho);
        Fila(der, g.agua, "AGUA", "Elimina a Bit. Byte puede cruzarla.", -45f, ancho, 80f, 84f);
        Fila(der, g.corrupto, "DATOS CORRUPTOS", "Te devuelven al último checkpoint. En algunos fosos también eliminan a Byte.", -135f, ancho, 80f, 84f);
        Fila(der, g.vida, "CORAZONES", "Cada golpe cuesta 1 y da 2 s de inmunidad (parpadeas). Sin corazones: SISTEMA CAIDO y reintentas el nivel.", -225f, ancho, 80f, 84f);
        return pag.gameObject;
    }
}
