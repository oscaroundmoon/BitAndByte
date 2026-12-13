using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Herramienta de una sola vez: arma el Nivel 3 a partir del Nivel 2.
public static class CrearNivel3
{
    const string Escena2 = "Assets/Scenes/Nivel2.unity";
    const string Escena3 = "Assets/Scenes/Nivel3.unity";
    const string Carpeta = "Assets/Sprites/Peligros/";

    // ───────── 1. Sprites del jefe ─────────
    /*sin menu*/
    public static void PrepararSprites()
    {
        Trocear(Carpeta + "jefe_reposo.png", 56, 56, new Vector2(0.5f, 0f));
        Trocear(Carpeta + "jefe_ataque.png", 56, 56, new Vector2(0.5f, 0f));
        Trocear(Carpeta + "jefe_morir.png", 56, 56, new Vector2(0.5f, 0f));
        Trocear(Carpeta + "jefe_tentaculo.png", 24, 80, new Vector2(0.5f, 0f));
        Trocear(Carpeta + "jefe_bala.png", 12, 12, new Vector2(0.5f, 0.5f));
        AssetDatabase.SaveAssets();
        Debug.Log("[Nivel3] Sprites del jefe listos.");
    }

    public static void Trocear(string ruta, int w, int h, Vector2 pivote)
    {
        AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate);
        var ti = (TextureImporter)AssetImporter.GetAtPath(ruta);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = 16f;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.SaveAndReimport();

        var lectura = new Texture2D(2, 2);
        lectura.LoadImage(File.ReadAllBytes(ruta));
        int tw = lectura.width;
        Object.DestroyImmediate(lectura);
        string nombre = Path.GetFileNameWithoutExtension(ruta);
        var rects = new List<SpriteRect>();
        for (int i = 0; i < tw / w; i++)
            rects.Add(new SpriteRect
            {
                name = nombre + "_" + i,
                rect = new Rect(i * w, 0, w, h),
                alignment = SpriteAlignment.Custom,
                pivot = pivote,
                spriteID = GUID.Generate()
            });

        var fabrica = new SpriteDataProviderFactories();
        fabrica.Init();
        var proveedor = fabrica.GetSpriteEditorDataProviderFromObject(ti);
        proveedor.InitSpriteEditorDataProvider();
        proveedor.SetSpriteRects(rects.ToArray());
        proveedor.Apply();
        ti.SaveAndReimport();
    }

    static Sprite[] Cuadros(string ruta)
    {
        return AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Sprite>().OrderBy(s => s.rect.x).ToArray();
    }

    // ───────── 2. Crear el nivel ─────────
    static Scene escena;

    static GameObject Raiz(string nombre)
    {
        return escena.GetRootGameObjects().FirstOrDefault(g => g.name == nombre);
    }

    static GameObject Clonar(GameObject origen, string nombre, float x, float y)
    {
        var c = Object.Instantiate(origen);
        c.name = nombre;
        c.transform.position = new Vector3(x, y, origen.transform.position.z);
        return c;
    }

    static GameObject Mover(string nombre, float x, float y)
    {
        var g = Raiz(nombre);
        if (g == null) { Debug.LogWarning("[Nivel3] No encontré " + nombre); return null; }
        g.transform.position = new Vector3(x, y, g.transform.position.z);
        return g;
    }

    /*sin menu*/
    public static void Crear()
    {
        PrepararSpritesSiHaceFalta();

        if (File.Exists(Escena3)) AssetDatabase.DeleteAsset(Escena3);
        AssetDatabase.CopyAsset(Escena2, Escena3);
        AssetDatabase.Refresh();
        escena = EditorSceneManager.OpenScene(Escena3, OpenSceneMode.Single);

        // ── plantillas a clonar (antes de borrar nada)
        var tReja = Raiz("Reja1");
        var tPlaca = Raiz("Placa4");
        var tRepisa = Raiz("Repisa1");
        var tCheck = Raiz("CheckPoint2");
        var tBug = Raiz("Bug");
        var tGusano = Raiz("Gusano");
        var tSpy = Raiz("Spyware");
        var tReja13 = Raiz("Reja13");

        var reja13Gate = Clonar(tReja13, "PuertaArena", 99.5f, 0f);
        reja13Gate.SetActive(false);
        var rejaB = Clonar(tReja, "RejaB", 71.5f, 0f);
        var placaB = Clonar(tPlaca, "PlacaB", 66f, 0f);
        var spy2 = Clonar(tSpy, "Spyware (1)", 56f, 1.5f);
        var gusano2 = Clonar(tGusano, "Gusano (2)", 62f, 0f);
        var bug3 = Clonar(tBug, "Bug (3)", 52f, 0f);
        var cp6 = Clonar(tCheck, "CheckPoint6", 100.5f, 0f);
        var repisaArena1 = Clonar(tRepisa, "RepisaArena1", 106.5f, 2.5f);
        var repisaArena2 = Clonar(tRepisa, "RepisaArena2", 111.5f, 2.5f);

        // ── borrar lo que sobra del nivel 2
        string[] borrar = { "Reja2", "Nodo2A", "Nodo3A", "Nodo4A", "PlacaRam", "Banda", "Bloque1", "Bloque2",
            "Techo1", "Techo2", "PisoFragil", "ZonaCorrupta", "CorruptoArriba", "CorruptoAbajo", "Memoria", "Repisa2" };
        foreach (var n in borrar) { var g = Raiz(n); if (g != null) Object.DestroyImmediate(g); }
        foreach (var g in escena.GetRootGameObjects().ToArray())
        {
            bool viento = g.name.StartsWith("Viento") || g.name.StartsWith("Ventilador") || g.name.StartsWith("CorrienteAire");
            if (viento && g.transform.position.x < 50f) Object.DestroyImmediate(g);
            else if (g.name.StartsWith("Seg")) Object.DestroyImmediate(g);
        }

        // ── zona A: bichos, gusano y la reja que abre Bit desde la repisa
        Mover("Bug", 12f, 0f);
        Mover("Gusano", 20f, 0f);
        Mover("Bug2", 28f, 0f);
        Mover("Repisa1", 24.5f, 2.5f);
        Mover("Nodo1A", 24.5f, 2.75f);
        Mover("Reja1", 30.5f, 0f);
        Mover("CheckPoint2", 33f, 0f);
        Mover("Fragmento", 24.5f, 5.3f);
        Mover("Fragmento2", 15.5f, 0.9f);

        // ── zona B: spyware y la placa de Byte
        Mover("Spyware", 40f, 1.5f);
        Mover("CheckPoint3", 52f, 0f);
        Mover("Fragmento3", 47f, 2.6f);
        Mover("Fragmento4", 60f, 2.6f);
        Mover("CheckPoint4", 73f, 0f);
        var abrir = new GameObject("AbrirRejaB").AddComponent<AbrirConPlaca>();
        abrir.entrada = placaB.GetComponent<PressurePlate>();
        abrir.puerta = rejaB.GetComponent<Door>();

        // ── zona C: compuerta binaria (13 = 8 + 4 + 1)
        Mover("Nota", 77.5f, 0.45f);
        var marcador = Raiz("Marcador13").GetComponent<BinaryDoor>();
        marcador.target = 13;
        var nota = Raiz("Nota").GetComponent<Nota>();
        nota.puerta = marcador;
        Raiz("PanelBinario").GetComponent<PanelBinario>().puerta = marcador;
        EditorUtility.SetDirty(marcador);

        // ── objetos
        var vida = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ItemVida.prefab"), escena);
        vida.name = "ItemVida"; vida.transform.position = new Vector3(101f, 0.9f, 0f);
        var fw = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ItemFirewall.prefab"), escena);
        fw.name = "ItemFirewall"; fw.transform.position = new Vector3(44.5f, 0.9f, 0f);
        var oc = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ItemOverclock.prefab"), escena);
        oc.name = "ItemOverclock"; oc.transform.position = new Vector3(103.5f, 0.9f, 0f);

        // ── terreno
        ConstruirSuelo();

        // ── arena del jefe
        Mover("ParedDerecha", 118.5f, 8f);
        var portal = Mover("Portal", 115.5f, 1f);
        portal.SetActive(false);
        CrearJefe(reja13Gate, portal, tGusano);

        // ── cámara, fondo y textos
        var cam = Raiz("Main Camera").GetComponent<CameraFollowTwo>();
        cam.minPosition = new Vector2(10f, 1f);
        cam.maxPosition = new Vector2(109f, 2f);
        var fondo = Raiz("Fondo");
        fondo.transform.position = new Vector3(59f, 3f, 0f);
        fondo.GetComponent<SpriteRenderer>().size = new Vector2(126f, 16f);

        foreach (var t in Resources.FindObjectsOfTypeAll<TMP_Text>())
        {
            if (t.gameObject.scene != escena) continue;
            if (t.text.Contains("NIVEL 2")) t.text = t.text.Replace("NIVEL 2", "NIVEL 3");
            else if (t.text.Contains("Nivel 2")) t.text = t.text.Replace("Nivel 2", "Nivel 3");
            EditorUtility.SetDirty(t);
        }

        // ── agregar a Build Settings
        var lista = EditorBuildSettings.scenes.ToList();
        if (!lista.Any(s => s.path == Escena3)) lista.Add(new EditorBuildSettingsScene(Escena3, true));
        EditorBuildSettings.scenes = lista.ToArray();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("[Nivel3] Nivel 3 creado y guardado.");
    }

    static void PrepararSpritesSiHaceFalta()
    {
        if (Cuadros(Carpeta + "jefe_reposo.png").Length != 4) PrepararSprites();
    }

    static TileBase T(int n)
    {
        return AssetDatabase.LoadAssetAtPath<TileBase>("Assets/Sprites/Tiles/suelo_tileset_" + n + ".asset");
    }

    static void ConstruirSuelo()
    {
        var suelo = Raiz("Grid").transform.Find("Suelo").GetComponent<Tilemap>();
        var deco = Raiz("Grid").transform.Find("Decoracion").GetComponent<Tilemap>();
        suelo.ClearAllTiles();
        deco.ClearAllTiles();

        // símbolo → tile (según el nivel 2)
        TileBase abajo = T(9), arriba = T(1), centro = T(5), arribaIzq = T(0), izq = T(4), arribaDer = T(2),
                 der = T(6), abajoDer = T(10), abajoIzq = T(8);
        int x0 = -2, x1 = 121;
        for (int x = x0; x <= x1; x++)
        {
            bool l = x == x0, r = x == x1;
            suelo.SetTile(new Vector3Int(x, -1, 0), l ? arribaIzq : (r ? arribaDer : arriba));
            for (int y = -2; y >= -3; y--)
                suelo.SetTile(new Vector3Int(x, y, 0), l ? izq : (r ? der : centro));
            suelo.SetTile(new Vector3Int(x, -4, 0), l ? abajoIzq : (r ? abajoDer : abajo));
        }
        suelo.CompressBounds();

        var tc = suelo.GetComponent<TilemapCollider2D>();
        if (tc != null) { tc.enabled = false; tc.enabled = true; }
        EditorUtility.SetDirty(suelo);
    }

    static void CrearJefe(GameObject puerta, GameObject portal, GameObject plantillaEnemigo)
    {
        var go = new GameObject("Jefe");
        go.layer = plantillaEnemigo.layer;
        go.transform.position = new Vector3(109f, 1f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        var srPlantilla = plantillaEnemigo.GetComponent<SpriteRenderer>();
        sr.sortingLayerID = srPlantilla.sortingLayerID;
        sr.sortingOrder = srPlantilla.sortingOrder + 1;
        sr.sharedMaterial = srPlantilla.sharedMaterial;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.8f, 3.2f);
        col.offset = new Vector2(0f, 2f);

        var j = go.AddComponent<JefeFinal>();
        j.vidaMax = 14;
        j.reposo = Cuadros(Carpeta + "jefe_reposo.png");
        j.ataque = Cuadros(Carpeta + "jefe_ataque.png");
        j.morir = Cuadros(Carpeta + "jefe_morir.png");
        j.bala = Cuadros(Carpeta + "jefe_bala.png");
        j.tentaculo = Cuadros(Carpeta + "jefe_tentaculo.png");
        j.minX = 103f;
        j.maxX = 115f;
        j.inicioX = 102f;
        j.puertaArena = puerta;
        j.portal = portal;
        j.bugPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bug.prefab");
        sr.sprite = j.reposo.Length > 0 ? j.reposo[0] : null;
        EditorUtility.SetDirty(j);
    }

    // ───────── 3. Nivel 2 → Nivel 3 ─────────
    /*sin menu*/
    public static void EnlazarNivel2()
    {
        escena = EditorSceneManager.OpenScene(Escena2, OpenSceneMode.Single);
        var goal = Object.FindFirstObjectByType<Goal>();
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PantallaCompletado.prefab");
        var pantalla = (GameObject)PrefabUtility.InstantiatePrefab(prefab, escena);
        pantalla.name = "PantallaCompletado";
        pantalla.SetActive(false);
        foreach (var b in pantalla.GetComponentsInChildren<BotonesNivel>(true)) { b.siguienteNivel = "Nivel3"; EditorUtility.SetDirty(b); }
        foreach (var t in pantalla.GetComponentsInChildren<TMP_Text>(true))
            if (t.text == "NIVEL 1") { t.text = "NIVEL 2"; EditorUtility.SetDirty(t); }

        for (int i = goal.onLevelComplete.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(goal.onLevelComplete, i);
        UnityEventTools.AddBoolPersistentListener(goal.onLevelComplete, pantalla.SetActive, true);
        EditorUtility.SetDirty(goal);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Debug.Log("[Nivel3] Nivel 2 ahora lleva al Nivel 3.");
    }
}
