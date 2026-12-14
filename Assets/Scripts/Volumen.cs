using UnityEngine;

// Volumen general del juego: un valor continuo de 0 a 1 (0 = silencio).
// Se guarda en el disco para que el siguiente arranque lo recuerde. Se aplica a todo el audio con AudioListener.volume.
public static class Volumen
{
    const string Clave = "VolumenGeneral";
    const string ClavePrevio = "VolumenPrevio";   // el último volumen antes de silenciar (para la tecla M)
    static float nivel = -1f;

    // Volumen actual (0 a 1). La primera vez lo lee del disco.
    public static float Nivel
    {
        get
        {
            if (nivel < 0f) nivel = Mathf.Clamp01(PlayerPrefs.GetFloat(Clave, 1f));
            return nivel;
        }
    }

    public static bool Silenciado => Nivel <= 0.001f;

    public static string Texto => Silenciado ? "SILENCIO" : "VOLUMEN " + Mathf.RoundToInt(Nivel * 100f) + "%";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        Aplicar();
    }

    static void Aplicar()
    {
        AudioListener.volume = Nivel;
    }

    // La barra llama a Fijar mientras se arrastra (guardar = false) y Guardar al soltar
    public static void Fijar(float valor, bool guardar = true)
    {
        nivel = Mathf.Clamp01(valor);
        if (nivel > 0.001f) PlayerPrefs.SetFloat(ClavePrevio, nivel);
        PlayerPrefs.SetFloat(Clave, nivel);
        if (guardar) PlayerPrefs.Save();
        Aplicar();
    }

    public static void Guardar()
    {
        PlayerPrefs.Save();
    }

    // Tecla M: silencia, o devuelve el volumen que había antes
    public static void AlternarSilencio()
    {
        if (Silenciado) Fijar(Mathf.Max(0.3f, PlayerPrefs.GetFloat(ClavePrevio, 1f)));
        else Fijar(0f);
    }
}
