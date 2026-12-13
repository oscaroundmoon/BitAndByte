using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesNivel : MonoBehaviour
{
    public string siguienteNivel = "Nivel2";

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Siguiente()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(siguienteNivel);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}