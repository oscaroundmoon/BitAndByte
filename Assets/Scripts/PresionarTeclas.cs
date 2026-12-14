using TMPro;
using UnityEngine;
using UnityEngine.UI;

// (Componentes de animación de la UI; ver también ComoJugar.cs)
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
