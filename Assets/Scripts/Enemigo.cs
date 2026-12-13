using UnityEngine;

// Base de los enemigos que se aturden (gusano, después spyware y jefe).
// Bit los aturde con la descarga; Byte los golpea solo si están aturdidos.
public abstract class Enemigo : MonoBehaviour
{
    public int vidaMax = 2;
    public float tiempoAturdido = 3f;

    protected int vida;
    float aturdidoHasta;

    public bool Aturdido => Time.time < aturdidoHasta;
    public bool Muerto { get; protected set; }

    protected virtual void Awake()
    {
        vida = vidaMax;
        ChoqueEnemigos.Registrar(gameObject);
    }

    // Ataque de Bit: si no está aturdido lo aturde; si ya lo está, le quita 1
    public void RecibirDescarga()
    {
        if (Muerto) return;
        if (Aturdido)
        {
            // cada descarga sobre un enemigo aturdido renueva el aturdimiento: así el cooldown no deja que se recupere entre golpes
            if (RenovarAturdimiento) aturdidoHasta = Time.time + tiempoAturdido;
            Danar(1);
            if (!Muerto) AlRecibirGolpe(true);
        }
        else
        {
            // algunos enemigos (el jefe) necesitan varias chispas seguidas para aturdirse
            if (DescargasParaAturdir > 1)
            {
                if (Time.time > ultimaDescarga + VentanaDescargas) descargas = 0;
                ultimaDescarga = Time.time;
                if (++descargas < DescargasParaAturdir) { AlRecibirChispa(descargas); return; }
                descargas = 0;
            }
            aturdidoHasta = Time.time + tiempoAturdido;
        }
    }

    int descargas;
    float ultimaDescarga;
    protected virtual int DescargasParaAturdir => 1;
    protected virtual float VentanaDescargas => 4f;     // tiempo máximo entre chispas para que cuenten juntas
    protected virtual void AlRecibirChispa(int acumuladas) { }

    protected virtual bool RenovarAturdimiento => true;

    // Ataque de Byte: solo hace daño (2) si el enemigo está aturdido
    public void RecibirGolpe()
    {
        if (Muerto || !Aturdido) return;
        Danar(2);
        if (!Muerto) AlRecibirGolpe(false);
    }

    // Después de cada golpe que sí hizo daño (porBit: descarga de Bit; si no, golpe de Byte)
    protected virtual void AlRecibirGolpe(bool porBit) { }

    // Puntos que da al morir (cada enemigo puede cambiarlo)
    protected virtual int Puntos => 200;

    protected virtual void Danar(int cantidad)
    {
        vida -= cantidad;
        if (vida > 0) return;
        Morir();
        if (ControlNivel.Instancia != null) ControlNivel.Instancia.SumarPuntos(Puntos);
    }

    // Lo usa el jefe: queda aturdido solo (por ejemplo, tras estrellarse contra el piso)
    protected void Aturdir(float segundos)
    {
        aturdidoHasta = Time.time + segundos;
    }

    // Lo usa el jefe al cambiar de fase: se recupera al instante
    protected void CancelarAturdimiento()
    {
        aturdidoHasta = 0f;
    }

    protected abstract void Morir();
}

// Los enemigos no chocan entre sí (no se empujan ni se atoran unos con otros).
public static class ChoqueEnemigos
{
    static readonly System.Collections.Generic.List<Collider2D> registrados = new System.Collections.Generic.List<Collider2D>();

    public static void Registrar(GameObject go)
    {
        registrados.RemoveAll(c => c == null);
        foreach (var nuevo in go.GetComponents<Collider2D>())
        {
            if (nuevo.isTrigger) continue;
            foreach (var otro in registrados)
                if (otro != null && otro.gameObject != go) Physics2D.IgnoreCollision(nuevo, otro, true);
            registrados.Add(nuevo);
        }
    }
}
