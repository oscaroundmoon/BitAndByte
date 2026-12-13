using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ExecuteAlways: el botón, la versión y los créditos también se ven en el editor (sin guardarse en la escena)
[ExecuteAlways]
public class MenuPrincipal : MonoBehaviour
{
    static readonly string[] Generados = { "BotonComoJugar", "TextoVersion", "TextoCreditos" };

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
        CrearBotonComoJugar();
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
        CrearBotonComoJugar();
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

    // El botón se arma solo, debajo del de jugar, con el mismo estilo de pixel art
    void CrearBotonComoJugar()
    {
        var canvasRt = transform as RectTransform;
        if (canvasRt == null) return;
        var jugar = canvasRt.Find("BotonJugar") as RectTransform;
        Vector2 pos = new Vector2(0f, -470f);
        if (jugar != null) pos = jugar.anchoredPosition + new Vector2(0f, -jugar.sizeDelta.y * 0.5f - 70f);

        var b = PixelUI.Boton(canvasRt, "COMO JUGAR", pos, new Vector2(520f, 90f), 30f, AbrirComoJugar);
        b.name = "BotonComoJugar";
        b.Seleccionar(false);
        if (!Application.isPlaying) return;
        var mover = b.gameObject.AddComponent<ResaltarAlPasar>();
        mover.boton = b;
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
