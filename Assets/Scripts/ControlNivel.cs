using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlNivel : MonoBehaviour
{
    public static ControlNivel Instancia;
    public int vidas = 3;
    public int vidasMax = 3;        // tope de la batería
    public int vidasExtraMax = 4;   // tope de la vida extra (agrega un 4.º corazón al HUD)
    public GameObject pantallaCaido;
    public int Fragmentos { get; private set; }        // de este nivel
    public int TotalFragmentos { get; private set; }   // de este nivel
    public int Puntos { get; private set; }
    public int PuntosInicio { get; private set; }      // puntos con los que se entró al nivel
    public int PuntosNivel => Puntos - PuntosInicio;   // lo ganado en este nivel

    // Lo que se ve en el marcador: lo de los niveles anteriores + lo de este
    public int FragmentosAcumulados => Progreso.fragmentos + Fragmentos;
    public int TotalAcumulado => Progreso.fragmentosTotal + TotalFragmentos;

    bool guardado;
    public bool NuevoRecord { get; private set; }       // al terminar el nivel: ¿se superó el récord?

    float escudoHasta;
    public bool EscudoActivo => Time.time < escudoHasta;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        TotalFragmentos = FindObjectsByType<Fragment>().Length;

        // El primer nivel empieza de cero; los demás continúan con lo que se traía
        if (SceneManager.GetActiveScene().name == "Nivel1") Progreso.Reiniciar();
        if (Progreso.vidas > 0) vidas = Mathf.Min(Progreso.vidas, vidasExtraMax);
        Puntos = Progreso.puntos;
        PuntosInicio = Puntos;
    }

    public void SumarPuntos(int cantidad)
    {
        Puntos += cantidad;
    }

    // Se llama al terminar el nivel: lo que se lleve se queda para el siguiente
    public void GuardarProgreso()
    {
        if (guardado) return;
        guardado = true;
        Progreso.vidas = vidas;
        Progreso.puntos = Puntos;
        NuevoRecord = Progreso.RegistrarRecord(Puntos);
        Progreso.fragmentos += Fragmentos;
        Progreso.fragmentosTotal += TotalFragmentos;
    }

    public void SumarFragmento()
    {
        Fragmentos++;
        var s = Sonidos.Instancia;
        if (s != null) s.Sonar(s.disquet);
    }

    // Devuelve false si ya estaba en el tope (para que el objeto no se gaste)
    public bool GanarVida(bool extra)
    {
        int tope = extra ? vidasExtraMax : vidasMax;
        if (vidas >= tope) return false;
        vidas++;
        return true;
    }

    public void ActivarEscudo(float segundos)
    {
        escudoHasta = Time.time + segundos;
    }

    public void PerderVida()
    {
        if (vidas <= 0) return;
        vidas--;
        var s = Sonidos.Instancia;

        if (vidas == 0)
        {
            // al reintentar vuelve con las vidas completas (los puntos regresan a los del inicio del nivel)
            if (Progreso.vidas < vidasMax) Progreso.vidas = vidasMax;
            if (s != null) s.Terminar(s.derrota);
            bool nuevo = Progreso.RegistrarRecord(Puntos);
            MostrarResultadoDerrota(nuevo);
            if (pantallaCaido != null) pantallaCaido.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (s != null) s.Sonar(s.golpe);
    }

    // En la pantalla de derrota, el subtítulo muestra los puntos logrados y el récord
    void MostrarResultadoDerrota(bool nuevo)
    {
        if (pantallaCaido == null) return;
        foreach (var t in pantallaCaido.GetComponentsInChildren<TMP_Text>(true))
        {
            if (t.name != "Subtitulo") continue;
            string rec = nuevo ? "<color=" + PixelUI.CianHex + ">NUEVO RECORD</color>" : "RECORD " + Progreso.Record.ToString("0000");
            t.text = "<color=" + PixelUI.AmarilloHex + ">PUNTOS " + Puntos.ToString("0000") + "</color>   " + rec;
            return;
        }
    }
}
