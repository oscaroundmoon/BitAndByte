using UnityEngine;
using TMPro;

public class Parpadeo : MonoBehaviour
{
    public float periodo = 1f;
    public float transparencia = 0.55f;

    TMP_Text texto;

    void Awake()
    {
        texto = GetComponent<TMP_Text>();
    }

    void Update()
    {
        bool encendido = Mathf.Repeat(Time.unscaledTime, periodo) < periodo / 2f;
        texto.alpha = encendido ? 1f : transparencia;
    }
}