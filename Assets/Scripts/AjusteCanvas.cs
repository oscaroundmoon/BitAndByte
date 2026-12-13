using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Mantiene visible TODA el área de la interfaz sin importar la forma de la ventana:
// si la ventana es más angosta que 16:9 se ajusta al ancho, y si es más ancha, al alto.
// Se activa solo (no hace falta ponerlo en la escena).
public class AjusteCanvas : MonoBehaviour
{
    float ultimoAncho, ultimoAlto;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Crear()
    {
        var go = new GameObject("AjusteCanvas");
        go.AddComponent<AjusteCanvas>();
        DontDestroyOnLoad(go);
    }

    void OnEnable() { SceneManager.sceneLoaded += AlCargar; }
    void OnDisable() { SceneManager.sceneLoaded -= AlCargar; }
    void AlCargar(Scene s, LoadSceneMode m) { Aplicar(); }

    void Update()
    {
        // cambia el tamaño de la ventana, o aparece un canvas nuevo (como la barra del jefe)
        if (Screen.width != ultimoAncho || Screen.height != ultimoAlto || Time.frameCount % 30 == 0)
        {
            ultimoAncho = Screen.width;
            ultimoAlto = Screen.height;
            Aplicar();
        }
    }

    static void Aplicar()
    {
        if (Screen.height <= 0) return;
        float aspecto = (float)Screen.width / Screen.height;
        foreach (var e in FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (e.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) continue;
            float refAspecto = e.referenceResolution.x / Mathf.Max(1f, e.referenceResolution.y);
            e.matchWidthOrHeight = aspecto < refAspecto ? 0f : 1f;
        }
    }
}
