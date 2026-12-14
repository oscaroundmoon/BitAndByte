using TMPro;
using UnityEngine;
using UnityEngine.UI;

// (Componentes de animación de la UI; ver también ComoJugar.cs)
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
