using UnityEngine;

// Panel que muestra qué bits (8-4-2-1) están encendidos y el número total.
// Cambia de color: morado mientras suma, verde si llega al objetivo y rojo si se pasa.
[RequireComponent(typeof(SpriteRenderer))]
public class PanelBinario : MonoBehaviour
{
    public Sprite hoja;                 // panel_binario: 16 columnas x 3 filas (sin llegar, correcto, de más)
    public BinaryDoor puerta;           // si se deja vacío, usa la que haya en la escena

    const int Ancho = 84, Alto = 30;
    Sprite[] marcos;
    SpriteRenderer sr;
    bool congelado;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        var tex = hoja.texture;
        marcos = new Sprite[48];
        for (int fila = 0; fila < 3; fila++)
            for (int col = 0; col < 16; col++)
                marcos[fila * 16 + col] = Sprite.Create(tex, new Rect(col * Ancho, (2 - fila) * Alto, Ancho, Alto),
                    new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect);
    }

    void Start()
    {
        if (puerta == null) puerta = FindAnyObjectByType<BinaryDoor>();
    }

    void Update()
    {
        if (congelado || puerta == null || puerta.bits == null) return;

        // ya se resolvió: se queda fijo en el número correcto
        if (puerta.Abierta)
        {
            congelado = true;
            sr.sprite = marcos[1 * 16 + Mathf.Clamp(puerta.target, 0, 15)];
            return;
        }

        int suma = 0;
        foreach (var b in puerta.bits)
            if (b.input != null && b.input.IsOn) suma += b.value;
        suma = Mathf.Clamp(suma, 0, 15);
        int fila = suma == puerta.target ? 1 : (suma > puerta.target ? 2 : 0);
        sr.sprite = marcos[fila * 16 + suma];
    }
}
