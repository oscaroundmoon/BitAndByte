using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Interfaz de la pantalla de pausa. Vive en el prefab Resources/PantallaPausa.
// Guarda las referencias a los textos y botones; PausaJuego le conecta las acciones.
public class PantallaPausa : MonoBehaviour
{
    public TMP_Text datos;
    public BotonPixel continuar, reiniciar, comoJugar, menu;

    // Las acciones de los botones no se guardan en el prefab: se conectan aquí al abrir la pausa.
    public void Conectar(System.Action alContinuar, System.Action alReiniciar, System.Action alComoJugar,
        System.Action alMenu)
    {
        var nav = GetComponent<NavegadorBotones>();
        if (nav == null) nav = gameObject.AddComponent<NavegadorBotones>();
        Enlazar(nav, continuar, alContinuar);
        Enlazar(nav, reiniciar, alReiniciar);
        Enlazar(nav, comoJugar, alComoJugar);
        Enlazar(nav, menu, alMenu);
        // la barra de volumen no está en el prefab: se dibuja aquí, debajo de los botones
        if (transform.Find("BarraVolumen") == null) BarraVolumen.Crear(transform, new Vector2(0f, -362f), new Vector2(560f, 86f));
    }

    static void Enlazar(NavegadorBotones nav, BotonPixel b, System.Action accion)
    {
        b.alClick = accion;
        var btn = b.GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => b.alClick?.Invoke());
        nav.Agregar(b);
    }

    // Dibuja toda la pantalla por código (es el respaldo si el prefab no existe).
    public void ConstruirEstructura()
    {
        var raiz = transform;

        var vel = PixelUI.Rect("Velo", raiz, Vector2.zero, Vector2.zero);
        PixelUI.Estirar(vel);
        var vi = vel.gameObject.AddComponent<Image>();
        vi.color = new Color(0.02f, 0.01f, 0.05f, 0.78f);

        PixelUI.Panel(raiz, "Marco", new Vector2(0f, 0f), new Vector2(760f, 860f), PixelUI.Cian,
            new Color(0.07f, 0.05f, 0.13f, 0.98f), 4f, 2);
        PixelUI.Texto(raiz, "PAUSA", 64f, PixelUI.Cian, new Vector2(0f, 340f), new Vector2(700f, 80f));

        var estado = PixelUI.Panel(raiz, "Estado", new Vector2(0f, 220f), new Vector2(620f, 130f), PixelUI.Morado,
            new Color(0.04f, 0.03f, 0.09f), 3f, 1);
        datos = PixelUI.Texto(estado.transform, "", 22f, Color.white, Vector2.zero, new Vector2(580f, 110f));
        datos.lineSpacing = 40f;

        var tam = new Vector2(560f, 82f);
        continuar = PixelUI.Boton(raiz, "CONTINUAR", new Vector2(0f, 80f), tam, 30f, null);
        reiniciar = PixelUI.Boton(raiz, "REINICIAR NIVEL", new Vector2(0f, -30f), tam, 26f, null);
        comoJugar = PixelUI.Boton(raiz, "COMO JUGAR", new Vector2(0f, -140f), tam, 28f, null);
        menu = PixelUI.Boton(raiz, "MENU PRINCIPAL", new Vector2(0f, -250f), tam, 26f, null);
    }
}
