using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Una sola vez: rellena los clips (.anim) y controllers (.controller) de Assets/Animaciones usando la API de Unity.
// Mantiene los mismos archivos (y guids), así que las escenas y prefabs siguen apuntando bien. No abre ni guarda escenas.
// [InitializeOnLoad] (desactivado: ya se reconstruyeron las animaciones)
public static class ReconstruirAnimaciones
{
    const string Clave = "BitByte_Animaciones_v1";

    [Serializable] public class Tecla { public float t; public string g; public string f; }
    [Serializable] public class ClipSpec { public string path; public float fps; public bool loop; public float stop; public Tecla[] keys; }
    [Serializable] public class Cond { public int m; public string p; public float th; }
    [Serializable] public class Par { public string n; public string t; public float d; }
    [Serializable] public class Est { public string n; public string clip; }
    [Serializable] public class Cualquiera { public int dst; public Cond[] conds; }
    [Serializable] public class CtrlSpec { public string path; public Par[] pars; public Est[] states; public Cualquiera[] anys; public int def; }
    [Serializable] public class Spec { public ClipSpec[] clips; public CtrlSpec[] ctrls; }

    static readonly Dictionary<string, Dictionary<string, Sprite>> cache = new Dictionary<string, Dictionary<string, Sprite>>();

    static ReconstruirAnimaciones()
    {
        EditorApplication.delayCall += Ejecutar;
    }

    static void Ejecutar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
        if (EditorPrefs.GetBool(Clave, false)) return;

        var rep = new StringBuilder();
        try
        {
            string ruta = Path.Combine(Application.dataPath, "Editor/AnimacionesSpec.json");
            if (!File.Exists(ruta)) return;
            var spec = JsonUtility.FromJson<Spec>(File.ReadAllText(ruta));
            foreach (var c in spec.clips) Clip(c, rep);
            foreach (var c in spec.ctrls) Controller(c, rep);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            rep.AppendLine("TERMINADO: " + spec.clips.Length + " clips, " + spec.ctrls.Length + " controllers");
            EditorPrefs.SetBool(Clave, true);
        }
        catch (Exception e)
        {
            rep.AppendLine("ERROR: " + e);
            Debug.LogError("ReconstruirAnimaciones: " + e);
        }
        try { File.WriteAllText(Path.Combine(Application.dataPath, "../_to_delete/reporte_animaciones.txt"), rep.ToString()); } catch { }
    }

    static Sprite BuscarSprite(string guid, string fid)
    {
        Dictionary<string, Sprite> d;
        if (!cache.TryGetValue(guid, out d))
        {
            d = new Dictionary<string, Sprite>();
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (!string.IsNullOrEmpty(p))
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(p))
                {
                    var s = o as Sprite;
                    if (s == null) continue;
                    string g; long l;
                    if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s, out g, out l)) d[l.ToString()] = s;
                }
            cache[guid] = d;
        }
        Sprite r;
        d.TryGetValue(fid, out r);
        return r;
    }

    static void Clip(ClipSpec c, StringBuilder rep)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(c.path);
        if (clip == null) { rep.AppendLine("NO EXISTE " + c.path); return; }
        var lista = new List<ObjectReferenceKeyframe>();
        int faltan = 0;
        foreach (var k in c.keys)
        {
            var sp = BuscarSprite(k.g, k.f);
            if (sp == null) faltan++;
            lista.Add(new ObjectReferenceKeyframe { time = k.t, value = sp });
        }
        // el último cuadro dura lo mismo que los demás
        if (lista.Count > 0 && c.stop > lista[lista.Count - 1].time + 0.0001f)
            lista.Add(new ObjectReferenceKeyframe { time = c.stop, value = lista[lista.Count - 1].value });
        var bind = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, bind, lista.ToArray());
        clip.frameRate = c.fps;
        var st = AnimationUtility.GetAnimationClipSettings(clip);
        st.loopTime = c.loop;
        st.startTime = 0f;
        st.stopTime = lista.Count > 0 ? lista[lista.Count - 1].time : 0f;
        AnimationUtility.SetAnimationClipSettings(clip, st);
        EditorUtility.SetDirty(clip);
        rep.AppendLine("clip " + c.path + " teclas=" + lista.Count + (faltan > 0 ? " SPRITES FALTANTES=" + faltan : ""));
    }

    static void Controller(CtrlSpec c, StringBuilder rep)
    {
        var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(c.path);
        if (ac == null) { rep.AppendLine("NO EXISTE " + c.path); return; }

        while (ac.parameters.Length > 0) ac.RemoveParameter(0);
        foreach (var p in c.pars)
        {
            var ap = new AnimatorControllerParameter { name = p.n };
            if (p.t == "float") { ap.type = AnimatorControllerParameterType.Float; ap.defaultFloat = p.d; }
            else if (p.t == "int") { ap.type = AnimatorControllerParameterType.Int; ap.defaultInt = (int)p.d; }
            else { ap.type = AnimatorControllerParameterType.Bool; ap.defaultBool = p.d != 0f; }
            ac.AddParameter(ap);
        }

        var sm = ac.layers[0].stateMachine;
        foreach (var t in sm.anyStateTransitions) sm.RemoveAnyStateTransition(t);
        foreach (var cs in sm.states) sm.RemoveState(cs.state);

        var estados = new AnimatorState[c.states.Length];
        for (int i = 0; i < c.states.Length; i++)
        {
            var e = sm.AddState(c.states[i].n, new Vector3(300 + 260 * (i / 8), 70 * (i % 8), 0));
            e.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(c.states[i].clip);
            e.writeDefaultValues = true;
            estados[i] = e;
        }
        sm.defaultState = estados[c.def];

        foreach (var a in c.anys)
        {
            var t = sm.AddAnyStateTransition(estados[a.dst]);
            t.hasExitTime = false;
            t.hasFixedDuration = true;
            t.duration = 0f;
            t.canTransitionToSelf = false;
            foreach (var cd in a.conds) t.AddCondition((AnimatorConditionMode)cd.m, cd.th, cd.p);
        }
        EditorUtility.SetDirty(ac);
        rep.AppendLine("controller " + c.path + " estados=" + c.states.Length + " transiciones=" + c.anys.Length);
    }
}
