using UnityEngine;

public class Detector_Fash : MonoBehaviour
{
    private bool yaChoque = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (!yaChoque && collision.CompareTag("Player"))
        {
            yaChoque = true;

            if (Controlador_Nivel.instancia != null)
            {
                Controlador_Nivel.instancia.RegistrarImpactoDash();
            }
        }
    }
}
