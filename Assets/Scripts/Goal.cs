using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Portal: el nivel termina cuando los dos están dentro. Collider como Is Trigger.
public class Goal : MonoBehaviour
{
    public UnityEvent onLevelComplete;

    readonly HashSet<PlayerController2D> inside = new HashSet<PlayerController2D>();
    bool done;

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p == null) return;
        inside.Add(p);
        if (done || inside.Count < 2) return;
        done = true;
        if (ControlNivel.Instancia != null) ControlNivel.Instancia.GuardarProgreso();
        Debug.Log("Nivel 1 completado");
        onLevelComplete?.Invoke();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p != null) inside.Remove(p);
    }
}
