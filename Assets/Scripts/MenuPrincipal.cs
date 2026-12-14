using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ExecuteAlways: el botón, la versión y los créditos también se ven en el editor (sin guardarse en la escena)
[ExecuteAlways]
public class MenuPrincipal : MonoBehaviour
{
    static readonly string[] Generados = { "BotonComoJugar", "BotonCreditos", "BotonSalir", "BarraVolumen", "TextoRecord", "TextoVersion", "TextoCreditos" };

    void OnEnable()
    {
        if (!Application.isPlaying) Armar();
    }

    void OnDisable()
    {
        if (!Application.isPlaying) Limpiar();
    }

    void Armar()
    {
        Limpiar();
        CrearBotones();
        CrearPie();
        // solo para vista previa: no se guardan en la escena ni aparecen en la jerarquía
        foreach (var n in Generados)
        {
            var t = transform.Find(n);
            if (t == null) continue;
            // sin scripts de comportamiento: la vista previa es solo imagen
            var bp = t.GetComponent<BotonPixel>();
            if (bp != null) DestroyImmediate(bp);
            foreach (var h in t.GetComponentsInChildren<Transform>(true)) h.gameObject.hideFlags = HideFlags.HideAndDontSave;
        }
    }

    void Limpiar()
    {
        foreach (var n in Generados)
        {
            var t = transform.Find(n);
            if (t == null) continue;
            if (Application.isPlaying) Destroy(t.gameObject); else DestroyImmediate(t.gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Limpiar();
        CrearBotones();
        CrearPie();
    }

    // Versión abajo a la izquierda y créditos abajo a la derecha
    void CrearPie()
    {
        var canvasRt = transform as RectTransform;
        if (canvasRt == null) return;
        Color c = PixelUI.Gris;
        var v = PixelUI.Texto(canvasRt, "Versión 1.0", 15f, c, Vector2.zero, new Vector2(500f, 28f), TextAlignmentOptions.BottomLeft);
        v.name = "TextoVersion";
        Anclar((RectTransform)v.transform, new Vector2(0f, 0f), new Vector2(24f, 14f));
        var cr = PixelUI.Texto(canvasRt, "Created by Oscar Manuel Valdes and Javier Enrique Morales Lopez", 15f, c,
            Vector2.zero, new Vector2(1200f, 28f), TextAlignmentOptions.BottomRight);
        cr.name = "TextoCreditos";
        Anclar((RectTransform)cr.transform, new Vector2(1f, 0f), new Vector2(-24f, 14f));
    }

    static void Anclar(RectTransform rt, Vector2 esquina, Vector2 margen)
    {
        rt.anchorMin = rt.anchorMax = esquina;
        rt.pivot = esquina;
        rt.anchoredPosition = margen;
    }

    public void Jugar()
    {
        Progreso.Reiniciar();
        SceneManager.LoadScene("Nivel1");
    }

    public void AbrirComoJugar()
    {
        ComoJugar.Abrir();
    }

    public void AbrirCreditos()
    {
        Creditos.Abrir();
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Los botones se arman solos, en una fila debajo del de jugar, con el mismo estilo de pixel art
    void CrearBotones()
    {
        var canvasRt = transform as RectTransform;
        if (canvasRt == null) return;
        var jugar = canvasRt.Find("BotonJugar") as RectTransform;
        float y = -428f;
        if (jugar != null) y = jugar.anchoredPosition.y - jugar.sizeDelta.y * 0.5f - 70f;

        var tam = new Vector2(440f, 90f);
        Hacer(canvasRt, "BotonComoJugar", "COMO JUGAR", new Vector2(-470f, y), tam, 28f, AbrirComoJugar);
        Hacer(canvasRt, "BotonCreditos", "CREDITOS", new Vector2(0f, y), tam, 28f, AbrirCreditos);
        Hacer(canvasRt, "BotonSalir", "SALIR", new Vector2(470f, y), tam, 28f, Salir);

        // barra de volumen arriba a la izquierda y récord arriba a la derecha
        BarraVolumen.Crear(canvasRt, new Vector2(-720f, 478f), new Vector2(420f, 80f), !Application.isPlaying);

        var rec = PixelUI.Texto(canvasRt, "RECORD " + Progreso.Record.ToString("0000"), 26f, PixelUI.Amarillo,
            new Vector2(580f, 482f), new Vector2(700f, 44f), TextAlignmentOptions.Right);
        rec.name = "TextoRecord";
    }

    BotonPixel Hacer(RectTransform padre, string nombre, string texto, Vector2 pos, Vector2 tam, float fuente, System.Action accion)
    {
        var b = PixelUI.Boton(padre, texto, pos, tam, fuente, accion);
        b.name = nombre;
        b.Seleccionar(false);
        if (!Application.isPlaying) return b;
        var mover = b.gameObject.AddComponent<ResaltarAlPasar>();
        mover.boton = b;
        return b;
    }

    void Update()
    {
        if (!Application.isPlaying) return;
        // atajo de teclado: H abre la guía
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.hKey.wasPressedThisFrame && !ComoJugar.Activo) AbrirComoJugar();
    }
}

public class ResaltarAlPasar : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler
{
    public BotonPixel boton;
    public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData e) { boton.Seleccionar(true); }
    public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e) { boton.Seleccionar(false); }
}
