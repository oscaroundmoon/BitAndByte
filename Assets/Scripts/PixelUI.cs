using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Herramientas para armar interfaz en estilo pixel art desde código:
// paneles con esquinas recortadas, botones, teclas, flechas y texto con la fuente del juego.
public static class PixelUI
{
    public static readonly Color Cian = new Color(0.36f, 1f, 0.75f);
    public static readonly Color Fondo = new Color(0.08f, 0.06f, 0.12f);
    public static readonly Color FondoOscuro = new Color(0.05f, 0.04f, 0.09f);
    public static readonly Color Morado = new Color(0.36f, 0.30f, 0.58f);
    public static readonly Color MoradoClaro = new Color(0.62f, 0.54f, 0.95f);
    public static readonly Color ColorBoton = new Color(0.40f, 0.33f, 0.70f);
    public static readonly Color Amarillo = new Color(1f, 0.89f, 0.24f);
    public static readonly Color Contorno = new Color(0.03f, 0.02f, 0.07f);
    public static readonly Color Gris = new Color(0.72f, 0.72f, 0.84f);
    public const string AmarilloHex = "#FFE23D";
    public const string CianHex = "#5CFFBF";

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // ───────── Sprites generados ─────────

    // Panel de 9 trozos: contorno oscuro, borde de color, sombra interior y relleno. Esquinas recortadas.
    public static Sprite PanelSprite(Color borde, Color relleno, float ppu, int grosor = 2)
    {
        string k = "P" + ColorUtility.ToHtmlStringRGBA(borde) + ColorUtility.ToHtmlStringRGBA(relleno) + ppu + "_" + grosor;
        if (cache.TryGetValue(k, out var hecho) && hecho != null) return hecho;

        int b = grosor + 2;          // contorno + borde + sombra
        int n = b * 2 + 2;
        var px = new Color32[n * n];
        Color sombra = Color.Lerp(relleno, Color.black, 0.28f);
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            int dx = Mathf.Min(x, n - 1 - x), dy = Mathf.Min(y, n - 1 - y);
            int d = Mathf.Min(dx, dy);
            Color c;
            if (dx + dy < 2) c = Color.clear;
            else if (dx + dy == 2 || d == 0) c = Contorno;
            else if (d <= grosor) c = borde;
            else if (d == grosor + 1) c = sombra;
            else c = relleno;
            px[y * n + x] = c;
        }
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.SetPixels32(px);
        tex.Apply(false, false);
        tex.hideFlags = HideFlags.HideAndDontSave;
        var s = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), ppu, 0,
            SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        s.hideFlags = HideFlags.HideAndDontSave;
        cache[k] = s;
        return s;
    }

    // Flecha de 7×7 (dir: 0 arriba, 1 derecha, 2 abajo, 3 izquierda)
    public static Sprite FlechaSprite(int dir)
    {
        string k = "F" + dir;
        if (cache.TryGetValue(k, out var hecho) && hecho != null) return hecho;
        const int n = 7;
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            // se dibuja apuntando arriba (y=0 es la fila de abajo) y se gira
            int ux = x, uy = y;
            switch (dir)
            {
                case 1: ux = 6 - y; uy = x; break;
                case 2: ux = 6 - x; uy = 6 - y; break;
                case 3: ux = y; uy = 6 - x; break;
            }
            bool on;
            if (uy <= 2) on = ux >= 2 && ux <= 4;                 // tallo
            else on = Mathf.Abs(ux - 3) <= 6 - uy;               // punta
            px[y * n + x] = on ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
        }
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.SetPixels32(px);
        tex.Apply(false, false);
        tex.hideFlags = HideFlags.HideAndDontSave;
        var s = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
        s.hideFlags = HideFlags.HideAndDontSave;
        cache[k] = s;
        return s;
    }

    // Banderita de checkpoint (8×8)
    public static Sprite BanderaSprite()
    {
        const string k = "BANDERA";
        if (cache.TryGetValue(k, out var hecho) && hecho != null) return hecho;
        string[] f =
        {
            ".OOOOO..",
            ".OCCCCO.",
            ".OCCCCCO",
            ".OCCCCO.",
            ".OOOOO..",
            ".O......",
            ".O......",
            "OOO.....",
        };
        var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        for (int y = 0; y < 8; y++)
        for (int x = 0; x < 8; x++)
        {
            char c = f[7 - y][x];
            Color col = c == 'O' ? Contorno : (c == 'C' ? Cian : Color.clear);
            tex.SetPixel(x, y, col);
        }
        tex.Apply(false, false);
        tex.hideFlags = HideFlags.HideAndDontSave;
        var s = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 100f);
        s.hideFlags = HideFlags.HideAndDontSave;
        cache[k] = s;
        return s;
    }

    // ───────── Interfaz (Canvas) ─────────

    public static Canvas CrearCanvas(string nombre, int orden)
    {
        var go = new GameObject(nombre);
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = orden;
        var cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        AsegurarEventSystem();
        return c;
    }

    public static void AsegurarEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    public static RectTransform Rect(string nombre, Transform padre, Vector2 pos, Vector2 tam)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    public static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static Image Panel(Transform padre, string nombre, Vector2 pos, Vector2 tam,
        Color borde, Color relleno, float escala = 3f, int grosor = 2)
    {
        var rt = Rect(nombre, padre, pos, tam);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = PanelSprite(borde, relleno, 100f / escala, grosor);
        img.type = Image.Type.Sliced;
        img.raycastTarget = false;
        return img;
    }

    public static Image Icono(Transform padre, Sprite sprite, Vector2 pos, Vector2 tam)
    {
        var rt = Rect("Icono", padre, pos, tam);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        img.enabled = sprite != null;
        return img;
    }

    public static TMP_Text Texto(Transform padre, string texto, float tam, Color color, Vector2 pos, Vector2 caja,
        TextAlignmentOptions alineacion = TextAlignmentOptions.Center, bool envolver = false)
    {
        var rt = Rect("Texto", padre, pos, caja);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        var g = GuiaAssets.Cargar();
        if (g != null && g.fuente != null) t.font = g.fuente;
        t.text = texto;
        t.fontSize = tam;
        t.color = color;
        t.alignment = alineacion;
        t.richText = true;
        t.textWrappingMode = envolver ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        if (envolver)
        {
            t.lineSpacing = 30f;
            t.enableAutoSizing = true;
            t.fontSizeMax = tam;
            t.fontSizeMin = Mathf.Max(8f, tam * 0.62f);
        }
        return t;
    }

    // Fondo de circuito repetido (como el de las pantallas de nivel)
    public static Image FondoCircuito(Transform padre, Color tinte, float escalaPixel = 6f)
    {
        var rt = Rect("FondoCircuito", padre, Vector2.zero, Vector2.zero);
        Estirar(rt);
        var img = rt.gameObject.AddComponent<Image>();
        img.raycastTarget = false;
        var g = GuiaAssets.Cargar();
        if (g != null && g.fondo != null)
        {
            img.sprite = g.fondo;
            img.type = Image.Type.Tiled;
            img.pixelsPerUnitMultiplier = 100f / (escalaPixel * g.fondo.pixelsPerUnit);
            img.color = tinte;
        }
        else img.color = new Color(0f, 0f, 0f, 0f);
        return img;
    }

    // Una tecla del teclado (con texto)
    public static float Tecla(Transform padre, string etiqueta, Vector2 pos, float fuente = 20f)
    {
        float ancho = Mathf.Max(56f, fuente * etiqueta.Length + 28f);
        var panel = Panel(padre, "Tecla" + etiqueta, pos, new Vector2(ancho, 56f), new Color(0.78f, 0.78f, 0.88f),
            new Color(0.20f, 0.17f, 0.32f), 3f, 1);
        Texto(panel.transform, etiqueta, fuente, Color.white, new Vector2(0f, 2f), new Vector2(ancho, 40f));
        return ancho;
    }

    // Tecla con flecha (dir: 0 arriba, 1 derecha, 2 abajo, 3 izquierda)
    public static float TeclaFlecha(Transform padre, int dir, Vector2 pos)
    {
        var panel = Panel(padre, "Flecha" + dir, pos, new Vector2(56f, 56f), new Color(0.78f, 0.78f, 0.88f),
            new Color(0.20f, 0.17f, 0.32f), 3f, 1);
        var ic = Icono(panel.transform, FlechaSprite(dir), new Vector2(0f, 2f), new Vector2(28f, 28f));
        ic.preserveAspect = true;
        return 56f;
    }

    // Fila de teclas de izquierda a derecha. "<", ">", "^" y "v" son flechas.
    public static float FilaTeclas(Transform padre, float xIzq, float y, params string[] teclas)
    {
        float x = xIzq;
        foreach (var t in teclas)
        {
            float ancho;
            if (t == "^" || t == ">" || t == "v" || t == "<")
            {
                int dir = t == "^" ? 0 : (t == ">" ? 1 : (t == "v" ? 2 : 3));
                ancho = 56f;
                TeclaFlecha(padre, dir, new Vector2(x + ancho / 2f, y));
            }
            else if (t == "/")
            {
                ancho = 20f;
                Texto(padre, "/", 20f, Gris, new Vector2(x + ancho / 2f, y), new Vector2(ancho, 40f));
            }
            else
            {
                ancho = Mathf.Max(56f, 20f * t.Length + 28f);
                Tecla(padre, t, new Vector2(x + ancho / 2f, y));
            }
            x += ancho + 8f;
        }
        return x - xIzq;
    }

    // Botón pixel art con selección por teclado
    public static BotonPixel Boton(Transform padre, string texto, Vector2 pos, Vector2 tam, float fuente,
        System.Action alClick)
    {
        var rt = Rect("Boton " + texto, padre, pos, tam);
        var img = rt.gameObject.AddComponent<Image>();
        img.type = Image.Type.Sliced;
        var b = rt.gameObject.AddComponent<BotonPixel>();
        b.normal = PanelSprite(MoradoClaro, ColorBoton, 100f / 3f, 2);
        b.activo = PanelSprite(Cian, new Color(0.22f, 0.17f, 0.42f), 100f / 3f, 2);
        img.sprite = b.normal;
        b.panel = img;
        b.alClick = alClick;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        btn.onClick.AddListener(() => b.alClick?.Invoke());

        b.texto = Texto(rt, texto, fuente, Color.white, new Vector2(0f, 2f), new Vector2(tam.x - 24f, tam.y));
        return b;
    }

    // ───────── Mundo (para las notas) ─────────

    public static SpriteRenderer SpriteMundo(Transform padre, string nombre, Sprite s, Vector3 pos, Vector2 tam,
        bool sliced, int capaId, int orden)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = s;
        if (sliced)
        {
            r.drawMode = SpriteDrawMode.Sliced;
            r.size = tam;
        }
        r.sortingLayerID = capaId;
        r.sortingOrder = orden;
        return r;
    }

    public static TextMeshPro TextoMundo(Transform padre, string texto, float fontSize, Color color, Vector3 pos,
        int capaId, int orden)
    {
        var go = new GameObject("Texto");
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        var t = go.AddComponent<TextMeshPro>();
        var g = GuiaAssets.Cargar();
        if (g != null && g.fuente != null) t.font = g.fuente;
        t.text = texto;
        t.fontSize = fontSize;
        t.color = color;
        t.richText = true;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        t.rectTransform.sizeDelta = new Vector2(10f, 1f);
        var mr = go.GetComponent<MeshRenderer>();
        mr.sortingLayerID = capaId;
        mr.sortingOrder = orden;
        return t;
    }
}

// Botón pixel art: guarda su imagen/texto y reacciona al puntero para marcar la selección.
public class BotonPixel : MonoBehaviour, IPointerEnterHandler
{
    public Image panel;
    public TMP_Text texto;
    public Sprite normal, activo;
    public System.Action alClick;
    public System.Action<BotonPixel> alEntrar;

    public void Seleccionar(bool s)
    {
        if (panel != null) panel.sprite = s ? activo : normal;
        if (texto != null) texto.color = s ? PixelUI.Amarillo : Color.white;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        alEntrar?.Invoke(this);
    }
}

// Mueve la selección entre botones con W/S o las flechas y acepta con Enter/Espacio.
public class NavegadorBotones : MonoBehaviour
{
    public readonly List<BotonPixel> botones = new List<BotonPixel>();
    int sel;

    public void Agregar(BotonPixel b)
    {
        botones.Add(b);
        b.alEntrar = x => Marcar(botones.IndexOf(x));
        Marcar(sel);
    }


    public void Marcar(int i)
    {
        if (botones.Count == 0) return;
        sel = Mathf.Clamp(i, 0, botones.Count - 1);
        for (int k = 0; k < botones.Count; k++) botones[k].Seleccionar(k == sel);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || botones.Count == 0) return;
        int n = botones.Count;
        if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) Marcar((sel + 1) % n);
        if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) Marcar((sel - 1 + n) % n);
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
            botones[sel].alClick?.Invoke();
    }
}
