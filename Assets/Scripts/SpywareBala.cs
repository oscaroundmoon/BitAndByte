using UnityEngine;

// Bala del Spyware: viaja recto, hace que el jugador reaparezca (salvo con escudo) y se rompe en las paredes.
public class SpywareBala : MonoBehaviour
{
    Vector2 direccion;
    float velocidad;
    Sprite[] cuadros;
    float fps = 12f;
    float vidaHasta;
    SpriteRenderer sr;

    public void Iniciar(Vector2 dir, float vel, Sprite[] frames)
    {
        direccion = dir.normalized;
        velocidad = vel;
        cuadros = frames;
        vidaHasta = Time.time + 5f;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
        if (cuadros != null && cuadros.Length > 0 && sr != null)
            sr.sprite = cuadros[(int)(Time.time * fps) % cuadros.Length];
        if (Time.time >= vidaHasta) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<PlayerController2D>();
        if (p != null)
        {
            bool escudo = ControlNivel.Instancia != null && ControlNivel.Instancia.EscudoActivo;
            if (!escudo) p.Respawn();
            Destroy(gameObject);
            return;
        }
        // se rompe contra el suelo y las paredes (no contra triggers ni enemigos)
        if (!other.isTrigger && other.GetComponent<Enemigo>() == null && other.GetComponent<Bug>() == null)
            Destroy(gameObject);
    }
}
