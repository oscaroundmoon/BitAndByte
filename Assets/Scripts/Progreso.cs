using UnityEngine;

// Estado que pasa de un nivel al otro (vidas, puntos y fragmentos). Se guarda al terminar cada nivel.
// El récord (la puntuación más alta) se guarda aparte, en el disco, y sobrevive a cerrar el juego.
public static class Progreso
{
    public static int vidas = -1;          // -1 = todavía no hay nada guardado
    public static int puntos;
    public static int fragmentos;          // fragmentos recogidos en niveles anteriores
    public static int fragmentosTotal;     // fragmentos que había en esos niveles

    const string ClaveRecord = "RecordPuntos";

    // Puntuación más alta registrada (0 si nunca se ha jugado)
    public static int Record => PlayerPrefs.GetInt(ClaveRecord, 0);

    // Guarda los puntos si superan el récord. Devuelve true si fue un récord nuevo.
    public static bool RegistrarRecord(int puntosLogrados)
    {
        if (puntosLogrados <= Record) return false;
        PlayerPrefs.SetInt(ClaveRecord, puntosLogrados);
        PlayerPrefs.Save();
        return true;
    }

    // Empieza una partida nueva: el récord NO se borra
    public static void Reiniciar()
    {
        vidas = -1;
        puntos = 0;
        fragmentos = 0;
        fragmentosTotal = 0;
    }
}
