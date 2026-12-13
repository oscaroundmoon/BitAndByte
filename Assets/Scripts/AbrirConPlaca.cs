using UnityEngine;

// Abre una reja cuando una placa (o nodo) se activa. Se queda abierta.
public class AbrirConPlaca : MonoBehaviour
{
    public BinaryInput entrada;
    public Door puerta;

    bool abierta;

    void Update()
    {
        if (abierta || entrada == null || puerta == null) return;
        if (entrada.IsOn)
        {
            abierta = true;
            puerta.Open();
        }
    }
}
