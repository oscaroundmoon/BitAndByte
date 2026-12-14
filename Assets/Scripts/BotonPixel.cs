using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Botón pixel art: guarda su imagen/texto y reacciona al puntero para marcar la selección.
public class BotonPixel : MonoBehaviour, IPointerEnterHandler
{
    public Image panel;
    public TMP_Text texto;
    public Sprite normal, activo;
    public System.Action alClick;
    public System.Action<BotonPixel> alEntrar;

    public void Seleccionar(bool s)
    {
        if (panel != null) panel.sprite = s ? activo : normal;
        if (texto != null) texto.color = s ? PixelUI.Amarillo : Color.white;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        alEntrar?.Invoke(this);
    }
}
