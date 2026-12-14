using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Genera UNA VEZ el prefab Assets/Resources/PantallaComoJugar.prefab con la pantalla "Cómo jugar".
// Después el prefab se edita a mano en el editor (doble clic en el prefab).
// No abre ni guarda escenas: todo se arma en una escena de vista previa.
public static class CrearPrefabComoJugar
{
    const string RutaPrefab = "Assets/Resources/PantallaComoJugar.prefab";
    const string CarpetaSprites = "Assets/Sprites/UI/ComoJugar";

    [MenuItem("Bit y Byte/Crear prefab Cómo jugar")]
    public static void Crear()
    {
        var activa = SceneManager.GetActiveScene();
        bool estabaSucia = activa.isDirty;

        if (!Directory.Exists(CarpetaSprites)) Directory.CreateDirectory(CarpetaSprites);
        AssetDatabase.Refresh();

        var vista = EditorSceneManager.NewPreviewScene();
        var go = new GameObject("PantallaComoJugar");
        SceneManager.MoveGameObjectToScene(go, vista);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        var cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();

        var cj = go.AddComponent<ComoJugar>();
        cj.ConstruirEstructura();

        int guardados = GuardarSpritesGenerados(go);
        PonerNombres(go);

        PrefabUtility.SaveAsPrefabAsset(go, RutaPrefab);
        Object.DestroyImmediate(go);
        EditorSceneManager.ClosePreviewScene(vista);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[CrearPrefabComoJugar] Prefab creado en " + RutaPrefab + " (" + guardados +
                  " sprites de panel/flecha guardados en " + CarpetaSprites + "). Escena activa '" + activa.name +
                  "' sucia antes: " + estabaSucia + ", ahora: " + activa.isDirty + " (no se guardó ninguna escena).");
    }

    // Los paneles, flechas y la banderita se dibujan por código (no son archivos): se guardan como PNG
    // para que el prefab pueda referenciarlos.
    static int GuardarSpritesGenerados(GameObject raiz)
    {
        var hechos = new Dictionary<Sprite, Sprite>();
        int n = 0;

        Sprite Convertir(Sprite s)
        {
            if (s == null || AssetDatabase.Contains(s)) return s;
            if (hechos.TryGetValue(s, out var ya)) return ya;
            string tipo = s.border.sqrMagnitude > 0f ? "panel" : (s.texture.width == 7 ? "flecha" : "bandera");
            string nombre = tipo + "_" + (++n).ToString("00");
            var nuevo = Exportar(s, nombre);
            hechos[s] = nuevo;
            return nuevo;
        }

        foreach (var im in raiz.GetComponentsInChildren<Image>(true))
        {
            var s = Convertir(im.sprite);
            if (s != im.sprite) im.sprite = s;
        }
        foreach (var b in raiz.GetComponentsInChildren<BotonPixel>(true))
        {
            b.normal = Convertir(b.normal);
            b.activo = Convertir(b.activo);
            if (b.panel != null) b.panel.sprite = b.normal;
        }
        foreach (var e in raiz.GetComponentsInChildren<EjemploBinario>(true))
        {
            e.spOn = Convertir(e.spOn);
            e.spOff = Convertir(e.spOff);
        }
        return n;
    }

    static Sprite Exportar(Sprite s, string nombre)
    {
        string ruta = CarpetaSprites + "/" + nombre + ".png";
        File.WriteAllBytes(ruta, s.texture.EncodeToPNG());
        AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate);

        var ti = (TextureImporter)AssetImporter.GetAtPath(ruta);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = s.pixelsPerUnit;
        ti.spriteBorder = s.border;
        ti.filterMode = FilterMode.Point;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        var ajustes = new TextureImporterSettings();
        ti.ReadTextureSettings(ajustes);
        ajustes.spriteMeshType = SpriteMeshType.FullRect;
        ajustes.spriteAlignment = (int)SpriteAlignment.Center;
        ti.SetTextureSettings(ajustes);
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
    }

    // Nombres claros en la Hierarchy del prefab (por defecto todo se llamaría "Texto" o "Icono")
    static void PonerNombres(GameObject raiz)
    {
        foreach (var t in raiz.GetComponentsInChildren<TMP_Text>(true))
        {
            string limpio = Regex.Replace(t.text, "<[^>]+>", "").Replace("\n", " ").Trim();
            if (limpio.Length > 28) limpio = limpio.Substring(0, 28) + "…";
            t.gameObject.name = "Texto - " + limpio;
        }
        foreach (var im in raiz.GetComponentsInChildren<Image>(true))
        {
            if (im.gameObject.name == "Icono" && im.sprite != null) im.gameObject.name = "Icono - " + im.sprite.name;
            else if (im.gameObject.name == "Linea") im.gameObject.name = "Separador";
        }
        foreach (var rt in raiz.GetComponentsInChildren<RectTransform>(true))
        {
            if (rt.gameObject.name != "Tarjeta") continue;
            foreach (Transform h in rt)
            {
                if (h.name.StartsWith("Texto - "))
                {
                    rt.gameObject.name = "Tarjeta " + h.name.Substring(8);
                    break;
                }
            }
        }
    }
}
