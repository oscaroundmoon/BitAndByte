using UnityEngine;
using UnityEngine.InputSystem;

// Atajos para probar sin recorrer todo el nivel.
// Solo existen dentro del editor de Unity o en una build de desarrollo (DEBUG); no hace falta ponerlo en la escena.
//   F9  -> los dos jugadores aparecen justo antes de la reja del jefe (caminas hacia adentro y empieza)
//   F10 -> los dos aparecen dentro de la arena y la pelea empieza de inmediato
//   F11 o F8 -> los dos aparecen en el portal de salida (para ver la pantalla de nivel completado)
//   F7  -> se pierden todas las vidas (para ver la pantalla de derrota)
#if UNITY_EDITOR || DEBUG
public class AtajosPrueba : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        var go = new GameObject("AtajosPrueba");
        go.AddComponent<AtajosPrueba>();
        DontDestroyOnLoad(go);   // sigue vivo al cambiar de nivel
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.f9Key.wasPressedThisFrame) Mover(-3f);
        if (kb.f10Key.wasPressedThisFrame) Mover(1.5f);
        if ((kb.f11Key.wasPressedThisFrame || kb.f8Key.wasPressedThisFrame)) AlPortal();
        if (kb.f7Key.wasPressedThisFrame) PerderTodo();
    }

    void PerderTodo()
    {
        var c = ControlNivel.Instancia;
        if (c == null) return;
        while (c.vidas > 0) c.PerderVida();
    }

    void AlPortal()
    {
        var portal = FindAnyObjectByType<Goal>();
        if (portal == null) { Debug.Log("AtajosPrueba: no hay portal en esta escena"); return; }
        Debug.Log("AtajosPrueba: los jugadores van al portal");
        foreach (var j in FindObjectsByType<PlayerController2D>())
        {
            var p = (Vector2)portal.transform.position;
            var rb = j.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.position = p;
            j.transform.position = p;
        }
    }

    void Mover(float desdeInicio)
    {
        var jefe = FindAnyObjectByType<JefeFinal>();
        if (jefe == null) return;   // F9 y F10 solo sirven en el nivel del jefe
        foreach (var j in FindObjectsByType<PlayerController2D>())
        {
            var p = new Vector2(jefe.inicioX + desdeInicio + (j.isHeavy ? 2.2f : 0f), jefe.sueloY + 0.1f);
            j.checkpoint = p;
            var rb = j.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.position = p;
            j.transform.position = p;   // sin quitar vidas
        }
    }
}
#endif
