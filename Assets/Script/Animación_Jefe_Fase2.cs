using UnityEngine;

public class Animación_Jefe_Fase2 : MonoBehaviour
{
    [Header("Referencia del Golpe")]
    public Transform puntoDeLanzamiento;
    public void AvisarGolpeCinematico()
    {
        if (Controlador_Nivel.instancia != null)
        {
            // Le manda la orden al controlador y le pasa la coordenada de dónde instanciar a Henry
            Controlador_Nivel.instancia.EjecutarLanzamientoHenry(puntoDeLanzamiento != null ? puntoDeLanzamiento : this.transform);
        }
    }
}
