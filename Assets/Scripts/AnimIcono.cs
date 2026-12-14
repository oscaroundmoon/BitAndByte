using TMPro;
using UnityEngine;
using UnityEngine.UI;

// (Componentes de animación de la UI; ver también ComoJugar.cs)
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
