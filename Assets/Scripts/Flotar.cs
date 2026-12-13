using UnityEngine;

public class Flotar : MonoBehaviour
{
    public float altura = 10f;
    public float duracion = 1.4f;

    RectTransform rect;
    Vector2 inicio;

    void Awake()
    {
        rect = (RectTransform)transform;
        inicio = rect.anchoredPosition;
    }

    void Update()
    {
        float fase = Mathf.PingPong(Time.unscaledTime / (duracion / 2f), 1f);
        rect.anchoredPosition = inicio + Vector2.up * Mathf.SmoothStep(0f, altura, fase);
    }
}