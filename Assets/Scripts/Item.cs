using UnityEngine;

// Objetos recogibles. Collider como Is Trigger.
public class Item : MonoBehaviour
{
    public enum Tipo { Vida, Bateria, Firewall, Overclock }

    public Tipo tipo;
    public float duracion = 8f;                 // Firewall y Overclock
    public float multiplicadorVelocidad = 1.6f; // Overclock

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        var control = ControlNivel.Instancia;
        if (p == null || control == null || !enabled) return;

        bool usado = true;
        switch (tipo)
        {
            case Tipo.Vida:     usado = control.GanarVida(true); break;
            case Tipo.Bateria:  usado = control.GanarVida(false); break;
            case Tipo.Firewall: control.ActivarEscudo(duracion); break;
            case Tipo.Overclock: p.ActivarVelocidad(multiplicadorVelocidad, duracion); break;
        }
        if (!usado) return;   // con las vidas llenas, el objeto se queda donde está

        enabled = false;
        var s = Sonidos.Instancia;
        if (s != null) s.Sonar(s.disquet);
        Destroy(gameObject);
    }
}
