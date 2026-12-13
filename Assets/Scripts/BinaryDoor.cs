using System;
using UnityEngine;

// Suma los valores encendidos y abre la compuerta cuando llega al objetivo.
public class BinaryDoor : MonoBehaviour
{
    [Serializable]
    public struct Bit
    {
        public BinaryInput input;   // placa o nodo
        public int value;           // 8, 4, 2 o 1
    }

    public Bit[] bits;
    public int target = 6;
    public Door door;

    [Header("Marcador (opcional)")]
    public SpriteRenderer tens, units;   // dos hijos sobre marcador_compuerta
    public Sprite[] digits;              // los 10 cuadros de numeros_10

    bool opened;
    public bool Abierta => opened;   // el panel binario se congela cuando ya se resolvió

    void Update()
    {
        if (opened) return;

        int sum = 0;
        foreach (var b in bits)
            if (b.input != null && b.input.IsOn) sum += b.value;

        Show(sum);

        if (sum == target)           // se queda abierta
        {
            opened = true;
            door.Open();
        }
    }

    void Show(int number)
    {
        if (digits == null || digits.Length < 10) return;
        if (tens != null) tens.sprite = digits[number / 10 % 10];
        if (units != null) units.sprite = digits[number % 10];
    }
}
