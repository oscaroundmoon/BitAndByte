using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Pantalla de pausa (Esc) para los niveles. Se crea sola; no hace falta ponerla en las escenas.
public class PausaJuego : MonoBehaviour
{
    static PausaJuego instancia;
    Canvas canvas;
    TMP_Text datos;
    bool pausado;
    float escalaPrevia = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        if (instancia != null) return;
        var go = new GameObject("PausaJuego");
        DontDestroyOnLoad(go);
        instancia = go.AddComponent<PausaJuego>();
        SceneManager.sceneLoaded += (s, m) => { if (instancia != null) instancia.Reiniciar(); };
    }

    void Reiniciar()
    {
        if (canvas != null) Destroy(canvas.gameObject);
        canvas = null;
        pausado = false;
        AudioListener.pause = false;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (!kb.escapeKey.wasPressedThisFrame && !kb.pKey.wasPressedThisFrame) return;
        if (ComoJugar.Activo || ComoJugar.FrameCierre == Time.frameCount) return;

        if (pausado) { Continuar(); return; }
        if (ControlNivel.Instancia == null) return;      // solo en los niveles
        if (Time.timeScale == 0f) return;                // ya hay otra pantalla (sistema caído / nivel completado)
        Pausar();
    }

    // Para pruebas desde el editor (menú BitByte)
    public static void Alternar()
    {
        if (instancia == null) return;
        if (instancia.pausado) instancia.Continuar();
        else if (ControlNivel.Instancia != null) instancia.Pausar();
    }

    void Pausar()
    {
        pausado = true;
        escalaPrevia = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;     // los efectos se congelan; la música sigue (ver Sonidos)
        Sonidos.Instancia?.EntrarInterfaz();
        Construir();
    }

    public void Continuar()
    {
        if (!pausado) return;
        pausado = false;
        Time.timeScale = escalaPrevia <= 0f ? 1f : escalaPrevia;
        AudioListener.pause = false;
        Sonidos.Instancia?.SalirInterfaz();
        if (canvas != null) Destroy(canvas.gameObject);
        canvas = null;
    }

    void Construir()
    {
        if (canvas != null) Destroy(canvas.gameObject);
        canvas = PixelUI.CrearCanvas("Pausa", 200);
        canvas.transform.SetParent(transform, false);
        var raiz = canvas.transform;

        var vel = PixelUI.Rect("Velo", raiz, Vector2.zero, Vector2.zero);
        PixelUI.Estirar(vel);
        var vi = vel.gameObject.AddComponent<Image>();
        vi.color = new Color(0.02f, 0.01f, 0.05f, 0.78f);

        PixelUI.Panel(raiz, "Marco", new Vector2(0f, 0f), new Vector2(760f, 860f), PixelUI.Cian,
            new Color(0.07f, 0.05f, 0.13f, 0.98f), 4f, 2);
        PixelUI.Texto(raiz, "PAUSA", 64f, PixelUI.Cian, new Vector2(0f, 340f), new Vector2(700f, 80f));

        // tarjetita de estado
        var estado = PixelUI.Panel(raiz, "Estado", new Vector2(0f, 220f), new Vector2(620f, 130f), PixelUI.Morado,
            new Color(0.04f, 0.03f, 0.09f), 3f, 1);
        datos = PixelUI.Texto(estado.transform, "", 22f, Color.white, Vector2.zero, new Vector2(580f, 110f));
        datos.lineSpacing = 40f;
        ActualizarDatos();

        var nav = canvas.gameObject.AddComponent<NavegadorBotones>();
        var tam = new Vector2(560f, 82f);
        nav.Agregar(PixelUI.Boton(raiz, "CONTINUAR", new Vector2(0f, 80f), tam, 30f, Continuar));
        nav.Agregar(PixelUI.Boton(raiz, "REINICIAR NIVEL", new Vector2(0f, -30f), tam, 26f, () =>
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }));
        nav.Agregar(PixelUI.Boton(raiz, "COMO JUGAR", new Vector2(0f, -140f), tam, 28f, AbrirGuia));
        nav.Agregar(PixelUI.Boton(raiz, "MENU PRINCIPAL", new Vector2(0f, -250f), tam, 26f, () =>
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene("Menu");
        }));
    }

    void ActualizarDatos()
    {
        if (datos == null) return;
        var c = ControlNivel.Instancia;
        string nivel = SceneManager.GetActiveScene().name.ToUpper().Replace("NIVEL", "NIVEL ");
        if (c == null) { datos.text = nivel; return; }
        datos.text = "<color=" + PixelUI.AmarilloHex + ">" + nivel + "</color>\n" +
                     "PTS " + c.Puntos.ToString("0000") + "   VIDAS " + c.vidas + "\n" +
                     "DISKETES " + c.FragmentosAcumulados + "/" + c.TotalAcumulado;
    }

    void AbrirGuia()
    {
        if (canvas != null) canvas.gameObject.SetActive(false);
        ComoJugar.Abrir(() =>
        {
            if (canvas != null) canvas.gameObject.SetActive(true);
        });
    }
}
