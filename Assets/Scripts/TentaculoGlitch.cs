using System.Collections;
using UnityEngine;

// Tentáculo del jefe: primero avisa en el piso, luego sale y daña a quien esté encima.
public class TentaculoGlitch : MonoBehaviour
{
    public float alto = 5.8f;          // cuánto sube
    public float duracionGolpe = 0.55f;

    Sprite[] cuadros;
    SpriteRenderer sr, franja, columna;
    BoxCollider2D zona;
    bool activo;
    static Sprite pixel;

    static Sprite Pixel()
    {
        if (pixel != null) return pixel;
        var t = new Texture2D(1, 1) { filterMode = FilterMode.Point };
        t.SetPixel(0, 0, Color.white);
        t.Apply();
        pixel = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0f), 1f);
        return pixel;
    }

    SpriteRenderer Marca(string nombre, Vector2 tam, Color color, int capa, int orden)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        go.transform.localScale = new Vector3(tam.x, tam.y, 1f);
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = Pixel();
        r.color = color;
        r.sortingLayerID = capa;
        r.sortingOrder = orden;
        return r;
    }

    public void Iniciar(Sprite[] frames, float tiempoAviso, int capa, int orden)
    {
        cuadros = frames;
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingLayerID = capa;
        sr.sortingOrder = orden;
        sr.enabled = false;
        if (cuadros != null && cuadros.Length > 0) sr.sprite = cuadros[0];

        franja = Marca("Franja", new Vector2(1.7f, 0.22f), new Color(1f, 0.24f, 0.35f, 0.9f), capa, orden - 1);
        columna = Marca("Columna", new Vector2(1.3f, alto), new Color(1f, 0.24f, 0.35f, 0.12f), capa, orden - 2);

        zona = gameObject.AddComponent<BoxCollider2D>();
        zona.isTrigger = true;
        zona.size = new Vector2(0.9f, alto);
        zona.offset = new Vector2(0f, alto * 0.5f);
        zona.enabled = false;

        StartCoroutine(Rutina(tiempoAviso));
    }

    IEnumerator Rutina(float aviso)
    {
        // aviso: parpadea en el piso
        float fin = Time.time + aviso;
        while (Time.time < fin)
        {
            bool on = (int)(Time.time * 14f) % 2 == 0;
            franja.enabled = on;
            columna.color = new Color(1f, 0.24f, 0.35f, on ? 0.18f : 0.06f);
            yield return null;
        }
        franja.enabled = false;
        columna.enabled = false;

        // golpe: sale rápido del piso
        activo = true;
        zona.enabled = true;
        sr.enabled = true;
        Sonidos.Instancia?.Sonar(Sonidos.Instancia.golpe);
        float inicio = Time.time;
        while (Time.time < inicio + duracionGolpe)
        {
            float t = (Time.time - inicio) / duracionGolpe;
            float escala = t < 0.2f ? Mathf.Lerp(0.05f, 1.15f, t / 0.2f) : 1.15f;
            if (t > 0.8f) escala = Mathf.Lerp(1.15f, 0.05f, (t - 0.8f) / 0.2f);
            transform.localScale = new Vector3(1f, escala, 1f);
            if (cuadros != null && cuadros.Length > 0)
                sr.sprite = cuadros[(int)(Time.time * 14f) % cuadros.Length];
            yield return null;
        }
        activo = false;
        Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!activo) return;
        var p = other.GetComponent<PlayerController2D>();
        if (p == null) return;
        bool escudo = ControlNivel.Instancia != null && ControlNivel.Instancia.EscudoActivo;
        if (!escudo) p.Respawn();
    }
}
