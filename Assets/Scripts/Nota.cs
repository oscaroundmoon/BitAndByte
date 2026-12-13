using TMPro;
using UnityEngine;

// Nota del nivel: parpadea en el piso y, cuando un jugador se acerca, muestra un globo
// en pixel art con el número que pide la compuerta y cómo se arma en binario (8-4-2-1).
public class Nota : MonoBehaviour
{
    public Sprite[] cuadros;            // nota (2 cuadros)
    public float fps = 2f;
    public float radio = 2.3f;
    public float alturaMax = 3f;
    public BinaryDoor puerta;           // si se deja vacío, usa la que haya en la escena

    SpriteRenderer sr;
    GameObject globo;
    float tiempoGlobo;
    static Sprite pixel;
    public static bool Forzar;          // solo para pruebas desde el editor

    const float EscalaGlobo = 2f / 3f;
    static readonly float[] pasosEscala = { 0.45f, 0.75f, 1.12f, 1f };

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (puerta == null) puerta = FindAnyObjectByType<BinaryDoor>();
        CrearGlobo();
    }

    void Update()
    {
        if (cuadros != null && cuadros.Length > 0)
            sr.sprite = cuadros[(int)(Time.time * fps) % cuadros.Length];

        bool cerca = false;
        foreach (var j in FindObjectsByType<PlayerController2D>())
        {
            Vector2 d = j.transform.position - transform.position;
            if (Mathf.Abs(d.x) < radio && Mathf.Abs(d.y) < alturaMax) { cerca = true; break; }
        }

        if (Forzar) cerca = true;
        if (globo == null) return;
        if (cerca && !globo.activeSelf) { globo.SetActive(true); tiempoGlobo = 0f; }
        else if (!cerca && globo.activeSelf) globo.SetActive(false);

        if (globo.activeSelf)
        {
            // aparece "a saltitos", como un pop-in de pixel art
            tiempoGlobo += Time.deltaTime;
            int paso = Mathf.Min((int)(tiempoGlobo / 0.05f), pasosEscala.Length - 1);
            float e = pasosEscala[paso];
            globo.transform.localScale = new Vector3(e, e, 1f);
        }
    }

    static Sprite Pixel()
    {
        if (pixel != null) return pixel;
        var t = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        t.SetPixel(0, 0, Color.white);
        t.Apply();
        pixel = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return pixel;
    }

    SpriteRenderer Bloque(string nombre, Transform padre, Vector2 pos, Vector2 tam, Color color, int orden)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(tam.x, tam.y, 1f);
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = Pixel();
        r.color = color;
        r.sortingLayerID = sr.sortingLayerID;
        r.sortingOrder = orden;
        return r;
    }

    void CrearGlobo()
    {
        int n = puerta != null ? puerta.target : 0;
        int o = sr.sortingOrder + 20;
        int capa = sr.sortingLayerID;

        const float ancho = 6.6f, alto = 3.5f;
        const float px = 0.1875f;            // 3 píxeles del juego

        globo = new GameObject("Globo");
        globo.transform.SetParent(transform, false);
        globo.transform.localPosition = new Vector3(0f, 0f, 0f);
        var raiz = new GameObject("Contenido").transform;
        raiz.SetParent(globo.transform, false);
        // el globo escala desde la punta de la cola (se infla hacia arriba)
        raiz.localPosition = new Vector3(0f, 0.5f, 0f);
        raiz.localScale = new Vector3(EscalaGlobo, EscalaGlobo, 1f);   // 2/3: los "píxeles" del globo quedan de 2 px del juego
        globo.transform.localPosition = new Vector3(0f, 0.1f, 0f);

        // cuerpo del globo
        var panel = PixelUI.PanelSprite(PixelUI.Cian, PixelUI.Fondo, 16f, 1);
        PixelUI.SpriteMundo(raiz, "Panel", panel, new Vector3(0f, 0.5f + alto / 2f, 0f), new Vector2(ancho, alto), true, capa, o);

        // cola: escalerita de píxeles hacia la nota
        for (int k = 0; k < 3; k++)
        {
            float y = 0.5f - px * (k + 0.5f);
            Bloque("ColaContorno" + k, raiz, new Vector2(0f, y), new Vector2(px * (6 - 2 * k), px), PixelUI.Contorno, o + 1);
            if (k < 2) Bloque("ColaBorde" + k, raiz, new Vector2(0f, y), new Vector2(px * (4 - 2 * k), px), PixelUI.Cian, o + 2);
            if (k < 1) Bloque("ColaRelleno" + k, raiz, new Vector2(0f, y), new Vector2(px * 2f, px), PixelUI.Fondo, o + 3);
        }
        // abre el borde del globo justo donde empieza la cola
        Bloque("ColaHueco", raiz, new Vector2(0f, 0.5f + px * 0.5f), new Vector2(px * 4f, px), PixelUI.Fondo, o + 3);

        float top = 0.5f + alto;       // borde superior del globo (en el espacio de 'raiz')

        // título
        var t1 = PixelUI.TextoMundo(raiz, "PUERTA = <color=" + PixelUI.AmarilloHex + ">" + n + "</color>", 5f, Color.white,
            new Vector3(0f, top - 0.62f, 0f), capa, o + 5);

        // celdas binarias 8-4-2-1
        int[] pesos = { 8, 4, 2, 1 };
        var partes = new System.Collections.Generic.List<int>();
        float yCelda = top - 1.72f;
        var spOn = PixelUI.PanelSprite(PixelUI.Cian, new Color(0.10f, 0.42f, 0.35f), 16f, 1);
        var spOff = PixelUI.PanelSprite(PixelUI.Morado, new Color(0.13f, 0.10f, 0.22f), 16f, 1);
        for (int i = 0; i < 4; i++)
        {
            bool on = (n & pesos[i]) != 0;
            if (on) partes.Add(pesos[i]);
            float x = (i - 1.5f) * 1.3f;
            PixelUI.SpriteMundo(raiz, "Celda" + pesos[i], on ? spOn : spOff, new Vector3(x, yCelda, 0f), new Vector2(1.05f, 1.05f), true, capa, o + 3);
            PixelUI.TextoMundo(raiz, on ? "1" : "0", 5f, on ? Color.white : PixelUI.Gris, new Vector3(x, yCelda - 0.02f, 0f), capa, o + 5);
            PixelUI.TextoMundo(raiz, pesos[i].ToString(), 3.5f, PixelUI.Amarillo, new Vector3(x, yCelda - 0.82f, 0f), capa, o + 5);
        }

        // suma
        string suma = partes.Count > 0 ? string.Join("+", partes) + " = " + n : "0";
        PixelUI.TextoMundo(raiz, suma, 3.5f, PixelUI.Cian, new Vector3(0f, 0.5f + 0.45f, 0f), capa, o + 5);

        globo.SetActive(false);
    }
}
