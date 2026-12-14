using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Barra de volumen de pixel art: se llena de izquierda a derecha y se ajusta con el mouse
// (clic o arrastrando). Con las flechas izquierda y derecha cambia de 10 en 10.
// La crea el código con BarraVolumen.Crear (menú principal y pausa).
public class BarraVolumen : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    const float Margen = 4f;

    RectTransform pista, relleno, perilla;
    TMP_Text etiqueta;
    float mostrado = -1f;

    // soloVista = true: solo se dibuja (para la vista previa del Editor)
    public static RectTransform Crear(Transform padre, Vector2 pos, Vector2 tam, bool soloVista = false)
    {
        var raiz = PixelUI.Rect("BarraVolumen", padre, pos, tam);

        // zona que recibe el mouse (invisible)
        var zona = raiz.gameObject.AddComponent<Image>();
        zona.color = new Color(0f, 0f, 0f, 0f);
        zona.raycastTarget = !soloVista;

        var texto = PixelUI.Texto(raiz, Volumen.Texto, 20f, Color.white, new Vector2(0f, tam.y * 0.26f), new Vector2(tam.x, tam.y * 0.42f));
        var pistaImg = PixelUI.Panel(raiz, "Pista", new Vector2(0f, -tam.y * 0.22f), new Vector2(tam.x, tam.y * 0.4f),
            PixelUI.MoradoClaro, PixelUI.FondoOscuro, 3f, 1);

        var rel = PixelUI.Rect("Relleno", pistaImg.transform, Vector2.zero, Vector2.zero);
        rel.anchorMin = new Vector2(0f, 0f);
        rel.anchorMax = new Vector2(0f, 1f);
        rel.pivot = new Vector2(0f, 0.5f);
        rel.anchoredPosition = new Vector2(Margen, 0f);
        rel.gameObject.AddComponent<Image>().color = PixelUI.Cian;
        rel.GetComponent<Image>().raycastTarget = false;

        var per = PixelUI.Rect("Perilla", pistaImg.transform, Vector2.zero, new Vector2(12f, tam.y * 0.4f + 12f));
        per.anchorMin = per.anchorMax = new Vector2(0f, 0.5f);
        var pi = per.gameObject.AddComponent<Image>();
        pi.color = PixelUI.Amarillo;
        pi.raycastTarget = false;

        if (!soloVista)
        {
            var b = raiz.gameObject.AddComponent<BarraVolumen>();
            b.pista = pistaImg.rectTransform;
            b.relleno = rel;
            b.perilla = per;
            b.etiqueta = texto;
        }
        else
        {
            // en la vista previa se dibuja con el volumen actual
            Dibujar(pistaImg.rectTransform, rel, per, texto, Volumen.Nivel);
        }
        return raiz;
    }

    static void Dibujar(RectTransform pista, RectTransform relleno, RectTransform perilla, TMP_Text etiqueta, float v)
    {
        float util = pista.rect.width - Margen * 2f;
        relleno.sizeDelta = new Vector2(util * v, -Margen * 2f);
        perilla.anchoredPosition = new Vector2(Margen + util * v, 0f);
        etiqueta.text = Volumen.Texto;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.wasPressedThisFrame) Volumen.Fijar(Volumen.Nivel - 0.1f);
            if (kb.rightArrowKey.wasPressedThisFrame) Volumen.Fijar(Volumen.Nivel + 0.1f);
        }
        if (Mathf.Approximately(mostrado, Volumen.Nivel)) return;
        mostrado = Volumen.Nivel;
        Dibujar(pista, relleno, perilla, etiqueta, mostrado);
    }

    // Convierte la posición del mouse en un valor de 0 a 1 sobre la pista
    void Ajustar(PointerEventData e, bool guardar)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(pista, e.position, e.pressEventCamera, out var local)) return;
        float v = Mathf.InverseLerp(pista.rect.xMin + Margen, pista.rect.xMax - Margen, local.x);
        if (v < 0.03f) v = 0f;          // cerca del borde izquierdo = silencio
        if (v > 0.97f) v = 1f;
        Volumen.Fijar(v, guardar);
    }

    public void OnPointerDown(PointerEventData e) { Ajustar(e, false); }
    public void OnDrag(PointerEventData e) { Ajustar(e, false); }
    public void OnPointerUp(PointerEventData e) { Volumen.Guardar(); }
}
