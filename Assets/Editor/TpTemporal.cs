using UnityEditor;
using UnityEngine;

public static class TpTemporal
{
    /*sin menu*/
    static void Alejar()
    {
        foreach (var p in Object.FindObjectsByType<PlayerController2D>(FindObjectsSortMode.None))
            if (p.name.Contains("Byte")) { p.transform.position += new Vector3(9f, 0f, 0f); }
    }
}
