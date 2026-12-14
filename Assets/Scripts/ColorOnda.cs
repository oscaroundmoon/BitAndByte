using TMPro;
using UnityEngine;
using UnityEngine.UI;

// (Componentes de animación de la UI; ver también ComoJugar.cs)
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
