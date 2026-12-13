using UnityEngine;
using UnityEngine.UI;
using TMPro;

// HUD inferior en pixel art: corazones a la izquierda, nivel y puntos al centro, diskete a la derecha.
public class MarcadorHUD : MonoBehaviour
{
    public Image[] corazones;
    public Sprite lleno, vacio;
    public TMP_Text textoFragmentos;

    TMP_Text textoPuntos;   // se crea solo, copiando el estilo del contador de fragmentos

    static readonly Color Cian = new Color(0.36f, 1f, 0.75f);
    static readonly Color Amarillo = new Color(1f, 0.89f, 0.24f);

    void Start()
    {
        if (textoFragmentos == null) return;
        var barra = textoFragmentos.transform.parent as RectTransform;

        // "12/12" no debe partirse en dos líneas: sin saltos y se encoge si no cabe
        textoFragmentos.textWrappingMode = TextWrappingModes.NoWrap;
        textoFragmentos.overflowMode = TextOverflowModes.Overflow;
        textoFragmentos.fontSizeMax = textoFragmentos.fontSize;
        textoFragmentos.fontSizeMin = 8f;
        textoFragmentos.enableAutoSizing = true;

        textoPuntos = Instantiate(textoFragmentos, barra);
        textoPuntos.name = "TextoPuntos";
        textoPuntos.color = Amarillo;

        if (PixelUI_Disponible()) Acomodar(barra);
    }

    static bool PixelUI_Disponible() { return true; }

    // ───────── Acomodo ─────────

    void Acomodar(RectTransform barra)
    {
        var morado = new Color(0.36f, 0.30f, 0.58f);
        var fondo = new Color(0.06f, 0.04f, 0.11f, 0.95f);

        // izquierda: corazones
        Caja(barra, "CajaVidas", new Vector2(0f, 0.5f), new Vector2(130f, -2f), new Vector2(236f, 56f), morado, fondo, 2f, 1);
        for (int i = 0; i < corazones.Length; i++)
        {
            var rt = corazones[i].rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(47f + i * 54f, -2f);
            rt.sizeDelta = new Vector2(42f, 36f);
            corazones[i].transform.SetAsLastSibling();
        }

        // centro: nivel + puntos
        Caja(barra, "CajaCentro", new Vector2(0.5f, 0.5f), new Vector2(0f, -2f), new Vector2(300f, 56f), morado, fondo, 2f, 1);
        var nivel = barra.Find("TextoNivel") as RectTransform;
        if (nivel != null)
        {
            nivel.anchorMin = nivel.anchorMax = new Vector2(0.5f, 0.5f);
            nivel.anchoredPosition = new Vector2(0f, 12f);
            nivel.sizeDelta = new Vector2(280f, 24f);
            var tn = nivel.GetComponent<TMP_Text>();
            if (tn != null) { tn.enableAutoSizing = false; tn.fontSize = 16f; tn.fontStyle = FontStyles.UpperCase; tn.color = Cian; tn.alignment = TextAlignmentOptions.Center; tn.textWrappingMode = TextWrappingModes.NoWrap; }
            nivel.SetAsLastSibling();
        }
        var rp = textoPuntos.rectTransform;
        rp.anchorMin = rp.anchorMax = new Vector2(0.5f, 0.5f);
        rp.anchoredPosition = new Vector2(0f, -14f);
        rp.sizeDelta = new Vector2(280f, 26f);
        textoPuntos.enableAutoSizing = false;
        textoPuntos.fontSize = 18f;
        textoPuntos.alignment = TextAlignmentOptions.Center;
        textoPuntos.transform.SetAsLastSibling();

        // derecha: diskete
        Caja(barra, "CajaDiskete", new Vector2(1f, 0.5f), new Vector2(-122f, -2f), new Vector2(214f, 56f), morado, fondo, 2f, 1);
        var icono = barra.Find("IconoFrag") as RectTransform;
        if (icono != null)
        {
            icono.anchorMin = icono.anchorMax = new Vector2(1f, 0.5f);
            icono.anchoredPosition = new Vector2(-196f, -2f);
            icono.sizeDelta = new Vector2(40f, 40f);
            icono.SetAsLastSibling();
        }
        var rf = textoFragmentos.rectTransform;
        rf.anchorMin = rf.anchorMax = new Vector2(1f, 0.5f);
        rf.anchoredPosition = new Vector2(-92f, -2f);
        rf.sizeDelta = new Vector2(112f, 36f);
        textoFragmentos.fontSizeMax = 18f;
        textoFragmentos.fontSize = 18f;
        textoFragmentos.color = Color.white;
        textoFragmentos.alignment = TextAlignmentOptions.Center;
        textoFragmentos.transform.SetAsLastSibling();
    }

    // Caja de pixel art (anclada); se manda al fondo para que el resto quede encima
    RectTransform Caja(RectTransform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam,
        Color borde, Color relleno, float escala, int grosor)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = rt.anchorMax = ancla;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        var img = go.GetComponent<Image>();
        img.sprite = PixelUI.PanelSprite(borde, relleno, 100f / escala, grosor);
        img.type = Image.Type.Sliced;
        img.raycastTarget = false;
        rt.SetAsFirstSibling();
        return rt;
    }

    int corazonesVisibles = -1;

    // Los corazones visibles (3, o 4 con la vida extra) quedan centrados en su caja
    void CentrarCorazones(int n)
    {
        if (n == corazonesVisibles || n <= 0) return;
        corazonesVisibles = n;
        const float centroCaja = 130f, paso = 54f;
        for (int i = 0; i < corazones.Length; i++)
        {
            var rt = corazones[i].rectTransform;
            rt.anchoredPosition = new Vector2(centroCaja + (i - (n - 1) * 0.5f) * paso, rt.anchoredPosition.y);
        }
    }

    void Update()
    {
        var control = ControlNivel.Instancia;
        if (control == null) return;

        for (int i = 0; i < corazones.Length; i++)
        {
            // el 4.º corazón (vida extra) solo aparece cuando se tiene
            corazones[i].enabled = i < control.vidasMax || i < control.vidas;
            corazones[i].sprite = i < control.vidas ? lleno : vacio;
        }
        CentrarCorazones(Mathf.Min(corazones.Length, Mathf.Max(control.vidasMax, control.vidas)));

        textoFragmentos.text = control.FragmentosAcumulados + "/" + control.TotalAcumulado;
        if (textoPuntos != null) textoPuntos.text = "PTS " + control.Puntos.ToString("0000");
    }
}
