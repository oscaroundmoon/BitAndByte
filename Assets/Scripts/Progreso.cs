// Estado que pasa de un nivel al otro (vidas, puntos y fragmentos). Se guarda al terminar cada nivel.
public static class Progreso
{
    public static int vidas = -1;          // -1 = todavía no hay nada guardado
    public static int puntos;
    public static int fragmentos;          // fragmentos recogidos en niveles anteriores
    public static int fragmentosTotal;     // fragmentos que había en esos niveles

    public static void Reiniciar()
    {
        vidas = -1;
        puntos = 0;
        fragmentos = 0;
        fragmentosTotal = 0;
    }
}
