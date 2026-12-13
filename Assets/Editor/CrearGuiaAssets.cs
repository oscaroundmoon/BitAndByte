using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

// Crea/actualiza Assets/Resources/GuiaAssets.asset con las referencias que necesita la UI hecha en código.
[InitializeOnLoad]
public static class CrearGuiaAssets
{
    const string Ruta = "Assets/Resources/GuiaAssets.asset";

    static CrearGuiaAssets()
    {
        EditorApplication.delayCall += () => Crear(false);
    }

    /*sin menu*/
    static void Manual() { Crear(true); }

    static Sprite S(string ruta, int indice = 0)
    {
        var todos = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/" + ruta).OfType<Sprite>()
            .OrderBy(s => s.rect.x).ThenBy(s => s.name).ToArray();
        if (todos.Length == 0) return null;
        return todos[Mathf.Min(indice, todos.Length - 1)];
    }

    static Sprite[] Todos(string ruta)
    {
        return AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/" + ruta).OfType<Sprite>()
            .OrderBy(s => s.rect.x).ThenBy(s => s.name).ToArray();
    }

    public static void Crear(bool forzar)
    {
        var g = AssetDatabase.LoadAssetAtPath<GuiaAssets>(Ruta);
        bool nuevo = g == null;
        if (nuevo) g = ScriptableObject.CreateInstance<GuiaAssets>();

        bool cambio = false;
        void Poner<T>(ref T campo, T valor) where T : Object
        {
            if (valor != null && (forzar || campo == null) && campo != valor) { campo = valor; cambio = true; }
        }

        Poner(ref g.fuente, AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/PressStart2P-Regular SDF.asset"));
        Poner(ref g.fondo, S("Escenario/fondo_circuito.png"));
        Poner(ref g.bit, S("Personajes/Bit/bit_reposo.png"));
        Poner(ref g.byteSpr, S("Personajes/Byte/byte_reposo.png"));
        Poner(ref g.bug, S("Peligros/bug_caminar.png"));
        Poner(ref g.gusano, S("Peligros/gusano_mover.png"));
        Poner(ref g.spyware, S("Peligros/spyware_flotar.png"));
        Poner(ref g.jefe, S("Peligros/jefe_reposo.png"));
        Poner(ref g.fragmento, S("Objetos/fragmento.png"));
        Poner(ref g.bateria, S("Objetos/pu_bateria.png"));
        Poner(ref g.vida, S("Objetos/pu_vida.png"));
        Poner(ref g.firewall, S("Objetos/pu_firewall.png"));
        Poner(ref g.overclock, S("Objetos/pu_overclock.png"));
        Poner(ref g.nodo, S("Objetos/nodo.png", 0));
        Poner(ref g.nodoOn, S("Objetos/nodo.png", 1));
        Poner(ref g.placa, S("Objetos/placa.png"));
        Poner(ref g.caja, S("Objetos/caja.png"));
        Poner(ref g.portal, S("Objetos/portal.png"));
        Poner(ref g.nota, S("Objetos/nota.png"));
        Poner(ref g.banda, S("Mecanicas/banda.png"));
        Poner(ref g.ventilador, S("Mecanicas/ventilador.png"));
        Poner(ref g.pisoFragil, S("Mecanicas/piso_fragil.png"));
        Poner(ref g.elevador, S("Objetos/elevador.png"));
        Poner(ref g.ram, S("Mecanicas/ram.png"));
        Poner(ref g.reja, S("Objetos/reja.png"));
        Poner(ref g.agua, S("Peligros/agua_superficie.png"));
        Poner(ref g.corrupto, S("Peligros/corrupto.png"));

        void Cuadros(ref Sprite[] campo, string ruta)
        {
            var v = Todos(ruta);
            if (v.Length == 0) return;
            if (forzar || campo == null || campo.Length == 0) { campo = v; cambio = true; }
        }
        Cuadros(ref g.animBit, "Personajes/Bit/bit_reposo.png");
        Cuadros(ref g.animByte, "Personajes/Byte/byte_reposo.png");
        Cuadros(ref g.animBug, "Peligros/bug_caminar.png");
        Cuadros(ref g.animGusano, "Peligros/gusano_mover.png");
        Cuadros(ref g.animSpyware, "Peligros/spyware_flotar.png");
        Cuadros(ref g.animJefe, "Peligros/jefe_reposo.png");
        Cuadros(ref g.animFragmento, "Objetos/fragmento.png");
        Cuadros(ref g.animPortal, "Objetos/portal.png");
        Cuadros(ref g.animVentilador, "Mecanicas/ventilador.png");
        Cuadros(ref g.animBanda, "Mecanicas/banda.png");
        Cuadros(ref g.animAgua, "Peligros/agua_superficie.png");
        Cuadros(ref g.animCorrupto, "Peligros/corrupto.png");

        if (nuevo)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
            AssetDatabase.CreateAsset(g, Ruta);
            AssetDatabase.SaveAssets();
            Debug.Log("GuiaAssets creado en " + Ruta);
        }
        else if (cambio)
        {
            EditorUtility.SetDirty(g);
            AssetDatabase.SaveAssets();
            Debug.Log("GuiaAssets actualizado");
        }
    }
}

// Cuando se importan sprites nuevos vuelve a revisar si falta algo.
public class GuiaAssetsPost : AssetPostprocessor
{
    static void OnPostprocessAllAssets(string[] a, string[] b, string[] c, string[] d)
    {
        EditorApplication.delayCall += () => CrearGuiaAssets.Crear(false);
    }
}
