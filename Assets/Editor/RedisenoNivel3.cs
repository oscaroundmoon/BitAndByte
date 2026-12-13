using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Mete en el nivel 3 las mecánicas de los niveles 1 y 2 (agua, banda, piso frágil, memoria RAM, ascensor)
// sin tocar la estructura que ya tiene.
public static class RedisenoNivel3
{
    const string E1 = "Assets/Scenes/Nivel1.unity", E2 = "Assets/Scenes/Nivel2.unity", E3 = "Assets/Scenes/Nivel3.unity";

    /*sin menu*/
    public static void Aplicar()
    {
        var s3 = EditorSceneManager.OpenScene(E3, OpenSceneMode.Single);
        var s1 = EditorSceneManager.OpenScene(E1, OpenSceneMode.Additive);
        var s2 = EditorSceneManager.OpenScene(E2, OpenSceneMode.Additive);
        try
        {
            if (Construir(s1, s2, s3))
            {
                EditorSceneManager.MarkSceneDirty(s3);
                EditorSceneManager.SaveScene(s3);
                Debug.Log("[Rediseno] Nivel 3 actualizado y guardado.");
            }
        }
        finally
        {
            SceneManager.SetActiveScene(s3);
            EditorSceneManager.CloseScene(s1, true);
            EditorSceneManager.CloseScene(s2, true);
        }
    }

    static GameObject Raiz(Scene s, string n) { return s.GetRootGameObjects().FirstOrDefault(g => g.name == n); }

    static Tilemap Mapa(Scene s, string n)
    {
        foreach (var g in s.GetRootGameObjects())
        {
            var t = g.transform.Find(n);
            if (t != null && t.GetComponent<Tilemap>() != null) return t.GetComponent<Tilemap>();
        }
        return null;
    }

    static GameObject Copiar(Scene origen, Scene destino, string nombre, float dx, float dy, string nuevo = null)
    {
        var src = Raiz(origen, nombre);
        if (src == null) { Debug.LogError("[Rediseno] No encuentro " + nombre); return null; }
        var c = Object.Instantiate(src);
        c.name = nuevo ?? nombre;
        SceneManager.MoveGameObjectToScene(c, destino);
        c.transform.position += new Vector3(dx, dy, 0f);
        return c;
    }

    static void Tiles(Tilemap src, Tilemap dst, int x0, int x1, int y0, int y1, int dx)
    {
        for (int x = x0; x <= x1; x++)
            for (int y = y0; y <= y1; y++)
                dst.SetTile(new Vector3Int(x + dx, y, 0), src.GetTile(new Vector3Int(x, y, 0)));
    }

    static T Cerca<T>(Scene s, float x, float tol = 0.6f) where T : Component
    {
        return Object.FindObjectsByType<T>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.gameObject.scene == s && Mathf.Abs(c.transform.position.x - x) < tol);
    }

    static void Poner(Component c, float x, float y)
    {
        if (c == null) { Debug.LogWarning("[Rediseno] Falta un objeto para mover a x=" + x); return; }
        c.transform.position = new Vector3(x, y, c.transform.position.z);
    }

    static void Reenlazar(NodeSwitch n, UnityAction accion)
    {
        for (int i = n.onActivated.GetPersistentEventCount() - 1; i >= 0; i--) UnityEventTools.RemovePersistentListener(n.onActivated, i);
        UnityEventTools.AddVoidPersistentListener(n.onActivated, accion);
        EditorUtility.SetDirty(n);
    }

    static bool Construir(Scene s1, Scene s2, Scene s3)
    {
        var suelo3 = Mapa(s3, "Suelo"); var deco3 = Mapa(s3, "Decoracion");
        var suelo1 = Mapa(s1, "Suelo"); var suelo2 = Mapa(s2, "Suelo"); var deco2 = Mapa(s2, "Decoracion");
        if (suelo3 == null || suelo1 == null || suelo2 == null) { Debug.LogError("[Rediseno] Faltan tilemaps"); return false; }

        // comprobaciones: que los terrenos de origen sean como los espero
        var fallos = new List<string>();
        for (int x = 45; x <= 51; x++) if (suelo1.GetTile(new Vector3Int(x, -1, 0)) != null) fallos.Add("N1 agua x" + x);
        if (suelo1.GetTile(new Vector3Int(44, -1, 0)) == null || suelo1.GetTile(new Vector3Int(52, -1, 0)) == null) fallos.Add("N1 bordes agua");
        for (int x = 44; x <= 54; x++) if (suelo2.GetTile(new Vector3Int(x, -1, 0)) != null) fallos.Add("N2 banda x" + x);
        if (suelo2.GetTile(new Vector3Int(43, -1, 0)) == null || suelo2.GetTile(new Vector3Int(55, -1, 0)) == null) fallos.Add("N2 bordes banda");
        for (int x = 66; x <= 73; x++) if (suelo2.GetTile(new Vector3Int(x, -1, 0)) != null) fallos.Add("N2 foso x" + x);
        if (suelo2.GetTile(new Vector3Int(65, -1, 0)) == null || suelo2.GetTile(new Vector3Int(74, -1, 0)) == null) fallos.Add("N2 bordes foso");
        if (suelo3.GetTile(new Vector3Int(36, 3, 0)) == null) fallos.Add("N3 losa");
        string[] necesarios1 = { "Agua", "Agua (1)", "Agua (2)", "Agua (3)", "Agua (4)", "Agua (5)", "Agua (6)", "Chispa1", "Chispa2", "PeligroAgua", "Elevador", "NodoElevador" };
        string[] necesarios2 = { "Banda", "Nodo3A", "ZonaCorrupta", "CorruptoAbajo", "CorruptoArriba", "Memoria", "PlacaRam", "Nodo4A", "PisoFragil" };
        foreach (var n in necesarios1) if (Raiz(s1, n) == null) fallos.Add("N1 " + n);
        foreach (var n in necesarios2) if (Raiz(s2, n) == null) fallos.Add("N2 " + n);
        if (fallos.Count > 0) { Debug.LogError("[Rediseno] No sigo: " + string.Join(", ", fallos)); return false; }

        // ───── 1. mover lo que estorba (antes de tocar el terreno)
        Poner(Cerca<Fragment>(s3, 15.5f), 11.5f, 1.7f);          // sobre el agua
        Poner(Cerca<Fragment>(s3, 47f), 46f, 9.1f);              // sobre la repisa del ascensor
        Poner(Cerca<Fragment>(s3, 54f), 56.7f, 0.8f);
        Poner(Cerca<Checkpoint>(s3, 52f), 50.5f, 0f);
        Poner(Cerca<Bug>(s3, 17f), 77f, 0f);
        Poner(Cerca<Gusano>(s3, 20f), 74.5f, 0f);
        Poner(Cerca<Bug>(s3, 28f), 60f, 0f);
        Poner(Cerca<Bug>(s3, 52f), 67.5f, 0f);

        // ───── 2. agua (nivel 1): Byte carga a Bit para cruzar
        Tiles(suelo1, suelo3, 44, 52, -4, -1, -37);
        foreach (var n in new[] { "Agua", "Agua (1)", "Agua (2)", "Agua (3)", "Agua (4)", "Agua (5)", "Agua (6)", "Chispa1", "Chispa2", "PeligroAgua" })
            Copiar(s1, s3, n, -37f, 0f);

        // ───── 3. memoria RAM y foso corrupto (nivel 2)
        Tiles(suelo2, suelo3, 65, 74, -4, -1, -45);
        if (deco2 != null && deco3 != null) Tiles(deco2, deco3, 65, 74, -4, -1, -45);
        Copiar(s2, s3, "ZonaCorrupta", -45f, 0f);
        Copiar(s2, s3, "CorruptoAbajo", -45f, 0f);
        Copiar(s2, s3, "CorruptoArriba", -45f, 0f);
        var placaRam = Copiar(s2, s3, "PlacaRam", 0f, 0f);
        placaRam.transform.position = new Vector3(18.2f, 0f, 0f);
        var memoria = Copiar(s2, s3, "Memoria", -45f, 0f);
        var pp = memoria.GetComponent<PoweredPlatforms>();
        pp.power = placaRam.GetComponent<PressurePlate>();
        EditorUtility.SetDirty(pp);
        var nodoRam = Copiar(s2, s3, "Nodo4A", 0f, 0f, "NodoRam");
        nodoRam.transform.position = new Vector3(29.5f, 0f, 0f);
        Reenlazar(nodoRam.GetComponent<NodeSwitch>(), pp.Save);

        // ───── 4. banda transportadora (nivel 2)
        Tiles(suelo2, suelo3, 43, 55, -4, -1, -10);
        var banda = Copiar(s2, s3, "Banda", -10f, 0f);
        var nodoBanda = Copiar(s2, s3, "Nodo3A", 0f, 0f, "NodoBanda");
        nodoBanda.transform.position = new Vector3(48.9f, 0f, 0f);
        Reenlazar(nodoBanda.GetComponent<NodeSwitch>(), banda.GetComponent<Conveyor>().Reverse);

        // ───── 5. cuarto escondido con piso frágil (nivel 2): Byte lo rompe cayendo encima
        for (int x = 50; x <= 56; x++) for (int y = -3; y <= -2; y++) suelo3.SetTile(new Vector3Int(x, y, 0), null);
        foreach (int x in new[] { 51, 52, 54, 55 }) suelo3.SetTile(new Vector3Int(x, -1, 0), null);
        var piso = Copiar(s2, s3, "PisoFragil", 0f, 0f);
        piso.transform.position = new Vector3(52f, -0.25f, 0f);
        var fragPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fragmento.prefab");
        var frag = (GameObject)PrefabUtility.InstantiatePrefab(fragPrefab, s3);
        frag.name = "FragmentoCuarto";
        frag.transform.position = new Vector3(53.5f, -2.4f, 0f);

        // ───── 6. ascensor (nivel 1) sobre la losa, con su repisa arriba
        var tLosa = suelo3.GetTile(new Vector3Int(36, 3, 0));
        for (int x = 43; x <= 48; x++) suelo3.SetTile(new Vector3Int(x, 7, 0), tLosa);
        var elev = Copiar(s1, s3, "Elevador", 0f, 0f);
        elev.transform.position = new Vector3(41f, 3.75f, 0f);
        var el = elev.GetComponent<Elevator>();
        el.rise = 4f;
        EditorUtility.SetDirty(el);
        var nodoEl = Copiar(s1, s3, "NodoElevador", 0f, 0f);
        nodoEl.transform.position = new Vector3(37.5f, 4f, 0f);
        Reenlazar(nodoEl.GetComponent<NodeSwitch>(), el.Activate);

        // refrescar colisiones
        foreach (var m in new[] { suelo3, deco3 }) { if (m == null) continue; m.CompressBounds(); EditorUtility.SetDirty(m); }
        var tc = suelo3.GetComponent<TilemapCollider2D>();
        if (tc != null) { tc.enabled = false; tc.enabled = true; }
        return true;
    }
}
