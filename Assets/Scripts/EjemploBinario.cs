using TMPro;
using UnityEngine;
using UnityEngine.UI;

// (Componentes de animación de la UI; ver también ComoJugar.cs)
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
