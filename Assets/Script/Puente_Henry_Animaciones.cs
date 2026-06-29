using UnityEngine;

public class Puente_Henry_Animaciones : MonoBehaviour
{
    private ControladorDeJugador cerebroPadre;

    void Start()
    {
        cerebroPadre = GetComponentInParent<ControladorDeJugador>();

        if (cerebroPadre == null)
        {
        }
    }

    // BORRAMOS EL UPDATE Y CREAMOS ESTA FUNCIÓN PÚBLICA PARA LA BANDERITA
    public void AvisarDesplomeFinal()
    {
        if (cerebroPadre != null)
        {
            // Le manda el mensaje al padre para que ejecute su código de la hitbox
            cerebroPadre.AjustarColliderFinalDesplome();
        }
    }
    public void AvisarGolpeConectado()
    {
        if (cerebroPadre != null)
        {
            // Le decimos al padre que ya es hora de hacer daño
            cerebroPadre.AplicarDanoBanderita();
        }
    }
    public void AvisarHenryLevantado()
    {
        if (Controlador_Nivel.instancia != null)
        {
            // Le manda el mensaje al nivel para que suelte a las bestias
            Controlador_Nivel.instancia.TerminarCinematicaYArrancarPelea();
        }
    }
}