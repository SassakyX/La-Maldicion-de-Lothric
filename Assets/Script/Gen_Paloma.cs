using UnityEngine;

public class Gen_Paloma : MonoBehaviour
{
    [Header("Ajustes del Generador")]
    public GameObject prefabPaloma; 
    public float tiempoMin = 4f;
    public float tiempoMax = 10f; 

    private float tiempoParaSiguiente;

    void Start()
    {
        ProgramarSiguientePaloma();
    }

    void Update()
    {
       
        tiempoParaSiguiente -= Time.deltaTime;

        if (tiempoParaSiguiente <= 0)
        {
            
            Instantiate(prefabPaloma, transform.position, Quaternion.identity);

           
            ProgramarSiguientePaloma();
        }
    }

    void ProgramarSiguientePaloma()
    {
        // Elegimos un número al azar para que no parezcan robots
        tiempoParaSiguiente = Random.Range(tiempoMin, tiempoMax);
    }
}