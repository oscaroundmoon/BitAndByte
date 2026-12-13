using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarNivel : MonoBehaviour
{
    public string siguiente = "Nivel2";
    public float espera = 3f;

    void OnEnable()
    {
        Invoke(nameof(Cargar), espera);
    }

    void Cargar()
    {
        SceneManager.LoadScene(siguiente);
    }
}