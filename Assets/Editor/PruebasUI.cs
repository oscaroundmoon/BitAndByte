using UnityEditor;
using UnityEngine;

// Atajos de menú para probar la UI en Play sin depender del teclado.
public static class PruebasUI
{
    /*sin menu*/
    static void Pausa() { if (Application.isPlaying) PausaJuego.Alternar(); }

    /*sin menu*/
    static void Globo() { Nota.Forzar = !Nota.Forzar; }

    /*sin menu*/
    static void NotaABit()
    {
        if (!Application.isPlaying) return;
        var nota = Object.FindAnyObjectByType<Nota>();
        if (nota == null) { Debug.Log("No hay Nota en esta escena"); return; }
        foreach (var p in Object.FindObjectsByType<PlayerController2D>())
            if (p.name.ToLower().Contains("bit"))
            {
                nota.transform.position = p.transform.position + new Vector3(1.8f, -0.3f, 0f);
                return;
            }
    }

    // ── Jefe ──
    static JefeFinal Jefe() { return Application.isPlaying ? Object.FindAnyObjectByType<JefeFinal>() : null; }

    /*sin menu*/
    static void JefeEmpezar()
    {
        var j = Jefe();
        if (j == null) return;
        foreach (var p in Object.FindObjectsByType<PlayerController2D>())
        {
            p.transform.position = new Vector3(j.inicioX + (p.isHeavy ? 3.5f : 2f), 0.6f, 0f);
            var rb = p.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }
        j.Prueba_Empezar();
    }

    /*sin menu*/ static void JefeFase2() { Jefe()?.Prueba_Fase(2); }
    /*sin menu*/ static void JefeFase3() { Jefe()?.Prueba_Fase(3); }
    /*sin menu*/ static void JA0() { Jefe()?.Prueba_Ataque(0); }
    /*sin menu*/ static void JA1() { Jefe()?.Prueba_Ataque(1); }
    /*sin menu*/ static void JA3() { Jefe()?.Prueba_Ataque(3); }
    /*sin menu*/ static void JA4() { Jefe()?.Prueba_Ataque(4); }
    /*sin menu*/ static void JA5() { Jefe()?.Prueba_Ataque(5); }
    /*sin menu*/ static void JA6() { Jefe()?.Prueba_Ataque(6); }

    /*sin menu*/
    static void Escudo() { if (Application.isPlaying && ControlNivel.Instancia != null) ControlNivel.Instancia.ActivarEscudo(120f); }
}
