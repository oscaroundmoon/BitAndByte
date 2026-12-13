using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Pone el icono del juego (Assets/Icono/icono_bitbyte.png) como icono del ejecutable.
// Se aplica solo una vez; si ya está puesto, no hace nada.
/*sin auto*/
public static class PonerIcono
{
    const string Ruta = "Assets/Icono/icono_bitbyte.png";

    static PonerIcono()
    {
        // EditorApplication.delayCall += Aplicar;   // desactivado: el icono se pone a mano en Player Settings
    }

    static void Aplicar()
    {
        var importador = AssetImporter.GetAtPath(Ruta) as TextureImporter;
        if (importador == null) return;

        if (importador.textureCompression != TextureImporterCompression.Uncompressed || importador.mipmapEnabled || !importador.isReadable)
        {
            importador.textureType = TextureImporterType.Default;
            importador.textureCompression = TextureImporterCompression.Uncompressed;
            importador.npotScale = TextureImporterNPOTScale.None;
            importador.mipmapEnabled = false;
            importador.filterMode = FilterMode.Point;
            importador.alphaIsTransparency = true;
            importador.isReadable = true;
            importador.SaveAndReimport();
        }

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Ruta);
        if (tex == null) return;

        var actual = PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Application);
        if (actual != null && actual.Length > 0 && actual[0] == tex) return;

        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { tex }, IconKind.Application);      // icono por defecto: lo usa el .exe de Windows
        AssetDatabase.SaveAssets();
        Debug.Log("Icono del juego aplicado: " + Ruta);
    }
}
