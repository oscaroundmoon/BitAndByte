using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;   
public class Sonidos : MonoBehaviour
{
    public static Sonidos Instancia;

    [Header("Efectos")]
    public AudioClip salto, disquet, golpe, aplastar, nodo, boton, victoria, derrota;

    [Header("Musica")]
    public AudioClip musicaMenu, musicaNivel;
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
        PonerMusica(escena.name);

        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var b in raiz.GetComponentsInChildren<Button>(true))
                b.onClick.AddListener(() => Sonar(boton));
    }

    void PonerMusica(string escena)
    {
        AudioClip clip = escena == "Menu" ? musicaMenu : musicaNivel;
        if (musica.clip == clip && musica.isPlaying) return;
        musica.clip = clip;
        musica.Play();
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