using UnityEngine;
using UnityEngine.Rendering.Universal;

// Sigue el punto medio entre los dos jugadores y ajusta el zoom: cerca usa la toma de siempre,
// y entre más se separan (a lo ancho o a lo alto) más se aleja para que se vean los dos.
public class CameraFollowTwo : MonoBehaviour
{
    public Transform bit, byteBot;
    public Vector2 minPosition = new Vector2(10f, 2.5f);
    public Vector2 maxPosition = new Vector2(90f, 2.5f);
    public float smooth = 0.2f;
    [Tooltip("Sube la toma para que quepa más espacio arriba (globos de las notas, saltos altos)")]
    public float desplazamientoY = 1.25f;

    [Header("Zoom dinámico")]
    [Tooltip("Tamaño ortográfico cuando están juntos (5.625 = 320x180 a 16 PPU, la toma de siempre)")]
    public float tamanoBase = 5.625f;
    public float tamanoMax = 12f;
    public float margenArriba = 2.6f;
    public float margenAbajo = 3.6f;     // incluye la barra del HUD
    public float margenLado = 3.5f;
    public float suavizadoZoom = 0.35f;

    Camera cam;
    Vector3 pos, velocity;
    float zoomVel;

    void Awake()
    {
        cam = GetComponent<Camera>();
        // el zoom continuo no es compatible con la cámara pixel-perfect (solo escala por números enteros)
        var ppc = GetComponent<PixelPerfectCamera>();
        if (ppc != null) ppc.enabled = false;
        if (cam != null) cam.orthographicSize = tamanoBase;
        pos = transform.position;
    }

    void LateUpdate()
    {
        if (bit == null || byteBot == null || cam == null) return;

        Vector3 mid = (bit.position + byteBot.position) * 0.5f;
        var goal = new Vector3(Mathf.Clamp(mid.x, minPosition.x, maxPosition.x),
                               Mathf.Clamp(mid.y, minPosition.y, maxPosition.y) + desplazamientoY,
                               transform.position.z);
        pos = Vector3.SmoothDamp(pos, goal, ref velocity, smooth);

        // zoom: el mayor tamaño que necesite cualquiera de los dos para quedar dentro de la pantalla
        float need = tamanoBase;
        float aspect = Mathf.Max(0.5f, cam.aspect);
        foreach (var t in new[] { bit, byteBot })
        {
            float dy = t.position.y - goal.y;
            need = Mathf.Max(need, dy > 0f ? dy + margenArriba : -dy + margenAbajo);
            need = Mathf.Max(need, (Mathf.Abs(t.position.x - goal.x) + margenLado) / aspect);
        }
        need = Mathf.Min(need, tamanoMax);
        cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, need, ref zoomVel, suavizadoZoom);

        // se ajusta a la cuadrícula de píxeles de la pantalla para que los sprites no tiemblen
        float porPixel = 2f * cam.orthographicSize / Mathf.Max(1, Screen.height);
        transform.position = new Vector3(Mathf.Round(pos.x / porPixel) * porPixel,
                                         Mathf.Round(pos.y / porPixel) * porPixel, pos.z);
    }
}
