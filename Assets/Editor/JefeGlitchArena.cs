using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

// Prepara los sprites glitch del jefe y agranda su arena en el Nivel 3.
public static class JefeGlitchArena
{
    const string Carpeta = "Assets/Sprites/Peligros/";
    const string Escena3 = "Assets/Scenes/Nivel3.unity";

    /*sin menu*/
    public static void TrocearGlitch()
    {
        CrearNivel3.Trocear(Carpeta + "jefe_glitch.png", 56, 56, new Vector2(0.5f, 0f));
        CrearNivel3.Trocear(Carpeta + "jefe_glitch_ataque.png", 56, 56, new Vector2(0.5f, 0f));
        CrearNivel3.Trocear(Carpeta + "jefe_disolver.png", 56, 56, new Vector2(0.5f, 0f));
        AssetDatabase.SaveAssets();
        Debug.Log("[Jefe] Sprites glitch listos.");
    }

    static Sprite[] Cuadros(string archivo)
    {
        return AssetDatabase.LoadAllAssetsAtPath(Carpeta + archivo).OfType<Sprite>()
            .OrderBy(s => s.rect.x).ToArray();
    }

    /*sin menu*/
    public static void AgrandarArena()
    {
        var escena = EditorSceneManager.OpenScene(Escena3, OpenSceneMode.Single);
        var jefe = Object.FindAnyObjectByType<JefeFinal>();
        if (jefe == null) { Debug.LogError("[Jefe] No encontré el JefeFinal en Nivel3"); return; }

        jefe.glitch = Cuadros("jefe_glitch.png");
        jefe.glitchAtaque = Cuadros("jefe_glitch_ataque.png");
        jefe.disolver = Cuadros("jefe_disolver.png");
        Debug.Log("[Jefe] sprites: glitch " + jefe.glitch.Length + ", ataque " + jefe.glitchAtaque.Length + ", disolver " + jefe.disolver.Length);

        const int E = 8; // columnas nuevas
        if (jefe.maxX < 120f)
        {
            // ── suelo: el borde derecho se convierte en suelo normal y se agregan E columnas
            var suelo = GameObject.Find("Suelo").GetComponent<Tilemap>();
            var b = suelo.cellBounds;
            int xR = b.xMax - 1;
            for (int y = b.yMin; y < b.yMax; y++)
            {
                var mid = suelo.GetTile(new Vector3Int(xR - 1, y, 0));
                var borde = suelo.GetTile(new Vector3Int(xR, y, 0));
                if (borde == null) continue;
                for (int i = 0; i < E; i++)
                    suelo.SetTile(new Vector3Int(xR + i, y, 0), mid != null ? mid : borde);
                suelo.SetTile(new Vector3Int(xR + E, y, 0), borde);
            }
            suelo.CompressBounds();
            var tc = suelo.GetComponent<TilemapCollider2D>();
            if (tc != null) { tc.enabled = false; tc.enabled = true; }
            EditorUtility.SetDirty(suelo);

            Desplazar("ParedDerecha", E);
            Desplazar("Portal", E);

            var cam = Object.FindAnyObjectByType<CameraFollowTwo>();
            if (cam != null)
            {
                cam.maxPosition = new Vector2(cam.maxPosition.x + E, cam.maxPosition.y);
                EditorUtility.SetDirty(cam);
            }

            var fondo = GameObject.Find("Fondo");
            if (fondo != null)
            {
                var r = fondo.GetComponent<SpriteRenderer>();
                fondo.transform.position += new Vector3(E / 2f, 0f, 0f);
                r.size = new Vector2(r.size.x + E, r.size.y);
                EditorUtility.SetDirty(fondo);
            }

            // repisas extra en la zona nueva
            var rep = GameObject.Find("RepisaArena2");
            if (rep != null)
            {
                foreach (var dx in new[] { 5f, 10f })
                {
                    var c = Object.Instantiate(rep, rep.transform.parent);
                    c.name = "RepisaArena" + (dx < 6f ? "3" : "4");
                    c.transform.position = rep.transform.position + new Vector3(dx, 0f, 0f);
                }
            }

            jefe.maxX += E;
            Debug.Log("[Jefe] Arena agrandada: " + jefe.minX + " a " + jefe.maxX);
        }
        EditorUtility.SetDirty(jefe);
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("[Jefe] Nivel3 guardado.");
    }

    /*sin menu*/
    public static void UnirPuertas()
    {
        var escena = EditorSceneManager.OpenScene(Escena3, OpenSceneMode.Single);
        var jefe = Object.FindAnyObjectByType<JefeFinal>();
        var todos = Resources.FindObjectsOfTypeAll<Transform>().Select(t => t.gameObject).Where(o => o.scene.IsValid()).ToArray();
        var binaria = todos.FirstOrDefault(o => o.name == "Reja13");
        var extra = todos.FirstOrDefault(o => o.name == "PuertaArena");
        if (jefe == null || binaria == null) { Debug.LogError("[Jefe] Falta el jefe o Reja13"); return; }
        jefe.puertaArena = binaria;
        if (extra != null) Object.DestroyImmediate(extra);
        EditorUtility.SetDirty(jefe);
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("[Jefe] Ahora la reja del binario se cierra al empezar la pelea. PuertaArena eliminada.");
    }

    static void Desplazar(string nombre, float dx)
    {
        var g = GameObject.Find(nombre);
        if (g == null)
        {
            // el portal empieza desactivado: GameObject.Find no lo encuentra
            g = Resources.FindObjectsOfTypeAll<Transform>().Select(t => t.gameObject)
                .FirstOrDefault(o => o.name == nombre && o.scene.IsValid());
        }
        if (g == null) { Debug.LogWarning("[Jefe] No encontré " + nombre); return; }
        g.transform.position += new Vector3(dx, 0f, 0f);
        EditorUtility.SetDirty(g);
    }
}
