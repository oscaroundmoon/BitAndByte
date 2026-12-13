using UnityEngine;

// Los 8 fragmentos opcionales. Collider como Is Trigger.
public class Fragment : MonoBehaviour
{

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController2D>() == null || !enabled) return;
        enabled = false;
        if (ControlNivel.Instancia != null) ControlNivel.Instancia.SumarFragmento();
        Destroy(gameObject);
    }
}
