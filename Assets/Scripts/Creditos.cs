using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Pantalla de créditos del menú principal. Se dibuja por código con PixelUI y se cierra con VOLVER, Esc o Retroceso.
public class Creditos : MonoBehaviour
{
    public static bool Activo;

    public static void Abrir()
    {
        if (Activo) return;
        PixelUI.AsegurarEventSystem();
        var canvas = PixelUI.CrearCanvas("Creditos", 300);
        canvas.gameObject.AddComponent<Creditos>().Construir();
    }

    void Construir()
    {
        Activo = true;
        var raiz = transform;

        var velo = PixelUI.Rect("Velo", raiz, Vector2.zero, Vector2.zero);
        PixelUI.Estirar(velo);
        velo.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0.02f, 0.01f, 0.05f, 0.9f);

        PixelUI.Panel(raiz, "Marco", Vector2.zero, new Vector2(1700f, 940f), PixelUI.Cian,
            new Color(0.07f, 0.05f, 0.13f, 0.98f), 4f, 2);
        PixelUI.Texto(raiz, "CREDITOS", 56f, PixelUI.Cian, new Vector2(0f, 395f), new Vector2(1400f, 70f));

        string[,] datos =
        {
            { "BIT & BYTE", "Videojuego cooperativo de plataformas hecho en Unity 6" },
            { "DESARROLLO", "Oscar Manuel Valdes y Javier Enrique Morales Lopez" },
            { "MATERIA", "Graficación ISC-501 - ITSG - Profa. Graciela Lugo Rubio" },
            { "ARTE", "Sprites en pixel art hechos a mano en Pixilart" },
            { "MUSICA", "FNAF: Pizzeria Simulator y FNAF World (Scott Cawthon)" },
            { "EFECTOS DE SONIDO", "Generados con jsfxr (sfxr.me)" },
            { "TIPOGRAFIA", "Press Start 2P (Google Fonts, licencia OFL)" },
            { "APOYO", "Claude (Anthropic): consultas de código y errores" }
        };
        float y = 300f;
        for (int i = 0; i < datos.GetLength(0); i++)
        {
            PixelUI.Texto(raiz, datos[i, 0], 20f, i == 0 ? PixelUI.Amarillo : PixelUI.Cian, new Vector2(0f, y), new Vector2(1500f, 30f));
            PixelUI.Texto(raiz, datos[i, 1], 20f, Color.white, new Vector2(0f, y - 34f), new Vector2(1550f, 30f));
            y -= 82f;
        }

        var nav = gameObject.AddComponent<NavegadorBotones>();
        nav.Agregar(PixelUI.Boton(raiz, "VOLVER", new Vector2(0f, -400f), new Vector2(300f, 72f), 26f, Cerrar));
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame) Cerrar();
    }

    void Cerrar()
    {
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        Activo = false;
    }
}
