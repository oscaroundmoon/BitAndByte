using TMPro;
using UnityEngine;
using UnityEngine.UI;

// (Componentes de animación de la UI; ver también ComoJugar.cs)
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
