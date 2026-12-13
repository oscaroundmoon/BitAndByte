using TMPro;
using UnityEngine;

// Referencias a la fuente y a los sprites que usan las pantallas hechas en código
// (Cómo jugar, Pausa, notas). Se llena sola desde Assets/Editor/CrearGuiaAssets.cs
// y vive en Assets/Resources/GuiaAssets.asset.
public class GuiaAssets : ScriptableObject
{
    public TMP_FontAsset fuente;
    public Sprite fondo;
    public Sprite bit, byteSpr;
    public Sprite bug, gusano, spyware, jefe;
    public Sprite fragmento, bateria, vida, firewall, overclock;
    public Sprite nodo, nodoOn, placa, caja, portal, nota;
    public Sprite banda, ventilador, pisoFragil, elevador, ram, reja;
    public Sprite agua, corrupto;

    // Cuadros de animación (para la pantalla Cómo jugar)
    public Sprite[] animBit, animByte, animBug, animGusano, animSpyware, animJefe;
    public Sprite[] animFragmento, animPortal, animVentilador, animBanda, animAgua, animCorrupto;

    // Cuadros que corresponden a un sprite de los de arriba (o null si no tiene animación)
    public Sprite[] AnimDe(Sprite s)
    {
        if (s == null) return null;
        if (s == bit) return animBit;
        if (s == byteSpr) return animByte;
        if (s == bug) return animBug;
        if (s == gusano) return animGusano;
        if (s == spyware) return animSpyware;
        if (s == jefe) return animJefe;
        if (s == fragmento) return animFragmento;
        if (s == portal) return animPortal;
        if (s == ventilador) return animVentilador;
        if (s == banda) return animBanda;
        if (s == agua) return animAgua;
        if (s == corrupto) return animCorrupto;
        return null;
    }

    static GuiaAssets instancia;

    public static GuiaAssets Cargar()
    {
        if (instancia == null) instancia = Resources.Load<GuiaAssets>("GuiaAssets");
        return instancia;
    }
}
