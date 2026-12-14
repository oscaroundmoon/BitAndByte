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
        if (kb.mKey.wasPressedThisFrame) Volumen.AlternarSilencio();     // M: silencio en cualquier pantalla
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

        PantallaPausa pantalla = null;
        var prefab = Resources.Load<GameObject>("PantallaPausa");
        if (prefab != null)
        {
            PixelUI.AsegurarEventSystem();
            var go = Instantiate(prefab, transform, false);
            go.name = "Pausa";
            pantalla = go.GetComponent<PantallaPausa>();
            if (pantalla == null || pantalla.datos == null || pantalla.continuar == null || pantalla.reiniciar == null ||
                pantalla.comoJugar == null || pantalla.menu == null)
            {
                Destroy(go);
                pantalla = null;
            }
            else canvas = go.GetComponent<Canvas>();
        }
        if (pantalla == null)
        {
            // Respaldo: si no existe el prefab, la pantalla se arma completa desde código
            canvas = PixelUI.CrearCanvas("Pausa", 200);
            canvas.transform.SetParent(transform, false);
            pantalla = canvas.gameObject.AddComponent<PantallaPausa>();
            pantalla.ConstruirEstructura();
        }

        datos = pantalla.datos;
        ActualizarDatos();
        pantalla.Conectar(Continuar, ReiniciarNivel, AbrirGuia, IrAlMenu);
    }

    void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void IrAlMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("Menu");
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
