using UnityEngine;
using UnityEngine.UI;

public class AnimarImagen : MonoBehaviour
{
    public Sprite[] cuadros;
    public float fps = 10f;

    Image imagen;

    void Awake()
    {
        imagen = GetComponent<Image>();
    }

    void Update()
    {
        if (cuadros.Length == 0) return;
        int i = (int)(Time.unscaledTime * fps) % cuadros.Length;
        imagen.sprite = cuadros[i];
    }
}