using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResumenNivel : MonoBehaviour
{
    public TMP_Text textoFragmentos;
    public Image[] corazones;
    public Sprite lleno, vacio;

    void Start()
    {
        Time.timeScale = 0f;
        var s = Sonidos.Instancia;
        if (s != null) s.Terminar(s.victoria);

        var control = ControlNivel.Instancia;
        if (control == null) return;

        control.GuardarProgreso();   // por si el portal no lo hizo ya
        textoFragmentos.text = Progreso.fragmentos + "/" + Progreso.fragmentosTotal;
        AjustarTextoFragmentos();

        PonerCorazones(control);
        CrearTextoPuntos(control);
    }

    // "12/12" no cabía en una línea: sin saltos, y el icono + texto se centran juntos dentro de la caja
    void AjustarTextoFragmentos()
    {
        var tf = textoFragmentos;
        tf.textWrappingMode = TextWrappingModes.NoWrap;
        tf.enableAutoSizing = false;
        tf.overflowMode = TextOverflowModes.Overflow;
        tf.alignment = TextAlignmentOptions.Center;
        tf.ForceMeshUpdate();

        var rt = tf.rectTransform;
        float w = Mathf.Ceil(tf.preferredWidth) + 4f;
        rt.sizeDelta = new Vector2(w, rt.sizeDelta.y);

        var icono = tf.transform.parent != null ? tf.transform.parent.Find("IconoFinal") as RectTransform : null;
        float anchoIcono = icono != null ? icono.sizeDelta.x : 0f;
        float hueco = icono != null ? 8f : 0f;
        float total = anchoIcono + hueco + w;
        float izq = -total / 2f;
        if (icono != null) icono.anchoredPosition = new Vector2(izq + anchoIcono / 2f, icono.anchoredPosition.y);
        rt.anchoredPosition = new Vector2(izq + anchoIcono + hueco + w / 2f, rt.anchoredPosition.y);
    }

    // Muestra todos los corazones que se llevan (también los extra), no solo los 3 de siempre
    void PonerCorazones(ControlNivel control)
    {
        if (corazones == null || corazones.Length == 0) return;

        int total = Mathf.Max(corazones.Length, control.vidas);
        var lista = new Image[total];
        for (int i = 0; i < total; i++)
        {
            if (i < corazones.Length) lista[i] = corazones[i];
            else
            {
                var molde = corazones[corazones.Length - 1];
                lista[i] = Instantiate(molde, molde.transform.parent);
                lista[i].name = "Vida" + (i + 1);
            }
        }

        // los centra con la misma separación que ya tenían
        float paso = 44f;
        if (corazones.Length > 1)
            paso = Mathf.Abs(corazones[1].rectTransform.anchoredPosition.x - corazones[0].rectTransform.anchoredPosition.x);
        float x0 = -paso * (total - 1) / 2f;
        for (int i = 0; i < total; i++)
        {
            var rt = lista[i].rectTransform;
            rt.anchoredPosition = new Vector2(x0 + paso * i, rt.anchoredPosition.y);
            lista[i].sprite = i < control.vidas ? lleno : vacio;
        }
    }

    // Puntos ganados en este nivel y total acumulado, debajo de las dos cajas
    void CrearTextoPuntos(ControlNivel control)
    {
        var molde = textoFragmentos;
        var padre = transform;                               // la pantalla completa
        var t = Instantiate(molde, padre);
        t.name = "TextoPuntos";
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, -158f);
        rt.sizeDelta = new Vector2(700f, 28f);
        t.alignment = TextAlignmentOptions.Center;
        t.enableAutoSizing = false;
        t.fontSize = 12f;
        t.overflowMode = TextOverflowModes.Overflow;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.color = new Color(1f, 0.89f, 0.24f);
        string rec = control.NuevoRecord ? "<color=" + PixelUI.CianHex + ">NUEVO RECORD</color>" : "RECORD " + Progreso.Record.ToString("0000");
        t.text = "PUNTOS TOTALES " + control.Puntos.ToString("0000") + "   " + rec;

        // los botones bajan un poco para que no se amontone
        foreach (var b in GetComponentsInChildren<Button>(true))
        {
            var brt = (RectTransform)b.transform;
            brt.anchoredPosition += new Vector2(0f, -16f);
        }
    }
}
