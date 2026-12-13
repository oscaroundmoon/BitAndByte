using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Componentes pequeños para animar la UI hecha en código. Todos usan tiempo sin escala
// para que sigan funcionando con la pausa (Time.timeScale = 0).

// Cambia los cuadros de un sprite y lo hace flotar un poco.
public class AnimIcono : MonoBehaviour
{
    public Image img;
    public Sprite[] cuadros;
    public float fps = 7f;
    public float amplitud = 3f;
    public float velocidad = 2.2f;
    public float fase;
    Vector2 baseY;
    bool listo;

    public static AnimIcono Poner(Image img, Sprite[] cuadros, float fps = 7f, float amplitud = 3f, float fase = 0f)
    {
        if (img == null) return null;
        var a = img.gameObject.AddComponent<AnimIcono>();
        a.img = img;
        a.cuadros = cuadros;
        a.fps = fps;
        a.amplitud = amplitud;
        a.fase = fase;
        return a;
    }

    void LateUpdate()
    {
        var rt = (RectTransform)transform;
        if (!listo) { baseY = rt.anchoredPosition; listo = true; }
        float t = Time.unscaledTime;
        if (cuadros != null && cuadros.Length > 1 && img != null)
        {
            int i = Mathf.FloorToInt((t + fase) * fps) % cuadros.Length;
            if (img.sprite != cuadros[i]) img.sprite = cuadros[i];
        }
        float dy = amplitud > 0f ? Mathf.Round(Mathf.Sin((t + fase) * velocidad) * amplitud) : 0f;
        rt.anchoredPosition = baseY + new Vector2(0f, dy);
    }
}

// Sube y baja un objeto (títulos, etc.)
public class FlotarUI : MonoBehaviour
{
    public float amplitud = 4f;
    public float velocidad = 2f;
    public float fase;
    Vector2 baseP;
    bool listo;

    void LateUpdate()
    {
        var rt = (RectTransform)transform;
        if (!listo) { baseP = rt.anchoredPosition; listo = true; }
        rt.anchoredPosition = baseP + new Vector2(0f, Mathf.Round(Mathf.Sin((Time.unscaledTime + fase) * velocidad) * amplitud));
    }
}

// Escala que late (flechas, pasos del combo)
public class Latido : MonoBehaviour
{
    public float cantidad = 0.12f;
    public float velocidad = 4f;
    public float fase;

    void LateUpdate()
    {
        float s = 1f + Mathf.Max(0f, Mathf.Sin((Time.unscaledTime + fase) * velocidad)) * cantidad;
        transform.localScale = new Vector3(s, s, 1f);
    }
}

// Una fila de teclas que "se aprieta" cada cierto tiempo.
public class PresionarTeclas : MonoBehaviour
{
    public float periodo = 1.8f;
    public float fase;
    Vector2 baseP;
    bool listo;

    void LateUpdate()
    {
        var rt = (RectTransform)transform;
        if (!listo) { baseP = rt.anchoredPosition; listo = true; }
        float t = Mathf.Repeat(Time.unscaledTime + fase, periodo);
        float dy = (t < 0.16f) ? -5f : 0f;
        rt.anchoredPosition = baseP + new Vector2(0f, dy);
    }
}

// Texto que cambia de color suavemente.
public class ColorOnda : MonoBehaviour
{
    public TMP_Text texto;
    public Color a = Color.white, b = Color.white;
    public float velocidad = 1.6f;

    void LateUpdate()
    {
        if (texto == null) return;
        texto.color = Color.Lerp(a, b, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * velocidad));
    }
}

// El ejemplo del acertijo binario va cambiando de número solo.
public class EjemploBinario : MonoBehaviour
{
    public Image[] celdas;
    public TMP_Text[] digitos;
    public TMP_Text titulo;
    public Sprite spOn, spOff;
    public int[] pesos = { 8, 4, 2, 1 };
    public int[] numeros = { 13, 6, 11, 5, 15, 9, 2, 10 };
    public float cada = 1.7f;
    public Color colOn = Color.white, colOff = Color.gray, colTitulo = Color.yellow;

    void LateUpdate()
    {
        float t = Time.unscaledTime;
        int paso = Mathf.FloorToInt(t / cada);
        float dentro = t / cada - paso;
        int idx = paso % numeros.Length;
        int n = numeros[idx];
        // Los bits se van encendiendo uno a uno al inicio de cada número.
        int mostrados = Mathf.Clamp(Mathf.FloorToInt(dentro * 8f), 0, 4);
        string suma = "";
        int total = 0;
        for (int i = 0; i < celdas.Length; i++)
        {
            bool bit = (n & pesos[i]) != 0;
            // el bit se enciende en su turno (de izquierda a derecha)
            bool on = bit && i < mostrados;
            if (dentro > 0.5f) on = bit;
            celdas[i].sprite = on ? spOn : spOff;
            digitos[i].text = on ? "1" : "0";
            digitos[i].color = on ? Color.white : colOff;
            if (on) { total += pesos[i]; suma += (suma.Length > 0 ? " + " : "") + pesos[i]; }
        }
        if (suma.Length == 0) suma = "0";
        titulo.text = "EJEMPLO: " + n + " = " + (dentro > 0.5f ? suma : "...");
        titulo.color = colTitulo;
    }
}
