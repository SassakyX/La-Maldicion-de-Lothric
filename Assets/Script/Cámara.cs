using System.Collections;
using UnityEngine;

public class Cámara : MonoBehaviour
{   [Header("Efectos Visuales")]
    public Cámara camaraJuego;
    public Transform objetivo;
    public float suavizado = 0.125f;
    public Vector3 offset;
    public float minX = -138;
    public float maxX;
    private bool estaTemblando = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (estaTemblando) return;
        Vector3 posicion = objetivo.position + offset;

        Vector3 posicionsuavizada = Vector3.Lerp(transform.position, posicion, suavizado);
        float xLimitada = Mathf.Max(posicionsuavizada.x, minX);
        transform.position = new Vector3 (xLimitada, posicionsuavizada.y,transform.position.z);
    }
    public IEnumerator Agitar(float duracion, float magnitud)
    {
        estaTemblando = true;
        // Guardamos la posición original para que la cámara no se quede chueca después
        Vector3 posicionOriginal = transform.localPosition;
        float tiempoPasado = 0f;

        while (tiempoPasado < duracion)
        {
            // Generamos un movimiento aleatorio en X y Y
            float x = Random.Range(-1f, 1f) * magnitud;
            float y = Random.Range(-1f, 1f) * magnitud;

            // Movemos la cámara a esa nueva posición vibratoria
            transform.localPosition = new Vector3(posicionOriginal.x + x, posicionOriginal.y + y, posicionOriginal.z);

            tiempoPasado += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = posicionOriginal;
        estaTemblando = false;
    }
}
