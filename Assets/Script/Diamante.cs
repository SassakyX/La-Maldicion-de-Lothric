using UnityEngine;

public class Diamante : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ControladorDeJugador henry = collision.GetComponentInParent<ControladorDeJugador>();

            if (henry != null)
            {

                henry.AñadirObjeto();

                Destroy(gameObject);
            }
        }
    }
}