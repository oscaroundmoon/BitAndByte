using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;   
public class Sonidos : MonoBehaviour
{
    public static Sonidos Instancia;

    [Header("Efectos")]
    public AudioClip salto, disquet, golpe, aplastar, nodo, boton, victoria, derrota;

    [Header("Musica")]
    public AudioClip musicaMenu, musicaNivel;                      // musicaNivel: respaldo si un nivel no tiene la suya
    public AudioClip musicaNivel1, musicaNivel2, musicaNivel3;
    public AudioClip musicaInterfaces;                             // pausa y "Cómo jugar"
    public AudioClip musicaJefe1, musicaJefe2;                     // pelea del jefe: fase 1 y fases 2-3
    [Range(0f, 1f)] public float volumenMusica = 0.4f;

    AudioSource efectos, musica, finales;

    void Awake()
    {
        if (Instancia != null) { Destroy(gameObject); return; }
        Instancia = this;
        DontDestroyOnLoad(gameObject);

        efectos = gameObject.AddComponent<AudioSource>();
        finales = gameObject.AddComponent<AudioSource>();
        musica = gameObject.AddComponent<AudioSource>();
        musica.loop = true;
        musica.volume = volumenMusica;
        musica.ignoreListenerPause = true;   // la música sigue sonando en la pantalla de pausa
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void Start()
    {
        if (Instancia == this) PonerMusica(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instancia != this) return;
        SceneManager.sceneLoaded -= AlCargarEscena;
        Instancia = null;
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        finales.Stop();
        interfaces = 0;          // las pantallas de la escena anterior ya no existen
        PonerMusica(escena.name);

        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var b in raiz.GetComponentsInChildren<Button>(true))
                b.onClick.AddListener(() => Sonar(boton));
    }

    AudioClip ClipDeEscena(string escena)
    {
        switch (escena)
        {
            case "Menu": return musicaMenu;
            case "Nivel1": return musicaNivel1 != null ? musicaNivel1 : musicaNivel;
            case "Nivel2": return musicaNivel2 != null ? musicaNivel2 : musicaNivel;
            case "Nivel3": return musicaNivel3 != null ? musicaNivel3 : musicaNivel;
            default: return musicaNivel;
        }
    }

    void PonerMusica(string escena)
    {
        AudioClip clip = ClipDeEscena(escena);
        if (interfaces > 0) { guardadaClip = clip; guardadaTiempo = 0f; return; }
        if (musica.clip == clip && musica.isPlaying) return;
        musica.clip = clip;
        musica.Play();
    }

    // ───────── Música de las pantallas (pausa, "Cómo jugar") ─────────
    // Al abrir una pantalla se guarda la música actual y su posición; al cerrar la última, se reanuda donde iba.
    int interfaces;
    AudioClip guardadaClip;
    float guardadaTiempo;
    bool guardadaSonaba;

    public void EntrarInterfaz()
    {
        interfaces++;
        if (interfaces > 1) return;
        guardadaClip = musica.clip;
        guardadaTiempo = musica.isPlaying ? musica.time : 0f;
        guardadaSonaba = musica.isPlaying;
        if (musicaInterfaces == null) return;
        musica.clip = musicaInterfaces;
        musica.Play();
    }

    public void SalirInterfaz()
    {
        if (interfaces <= 0) return;
        interfaces--;
        if (interfaces > 0) return;
        if (musicaInterfaces == null) return;
        musica.clip = guardadaClip;
        if (guardadaClip == null || !guardadaSonaba) { musica.Stop(); return; }
        musica.Play();
        if (guardadaTiempo > 0f && guardadaTiempo < guardadaClip.length) musica.time = guardadaTiempo;
    }

    // Cambia la música de fondo (el jefe la usa por fases); si hay una pantalla abierta, queda lista para al cerrarla
    public void CambiarMusica(AudioClip clip)
    {
        if (clip == null) return;
        if (interfaces > 0) { guardadaClip = clip; guardadaTiempo = 0f; guardadaSonaba = true; return; }
        if (musica.clip == clip && musica.isPlaying) return;
        musica.clip = clip;
        musica.Play();
    }

    // Vuelve a la música normal del nivel actual
    public void MusicaDelNivel()
    {
        CambiarMusica(ClipDeEscena(SceneManager.GetActiveScene().name));
    }

    public void Sonar(AudioClip clip)
    {
        if (clip != null) efectos.PlayOneShot(clip);
    }

    public void Terminar(AudioClip clip)
    {
        musica.Stop();
        finales.clip = clip;
        finales.Play();
    }

}