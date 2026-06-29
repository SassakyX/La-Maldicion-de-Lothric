using System.Collections;
using UnityEngine;

public class Gestor_Música : MonoBehaviour
{
    public AudioSource audioSource;

    public void CambiarCancion(AudioClip nuevaCancion, float tiempoFundido)
    {
        StartCoroutine(TransicionMusica(nuevaCancion, tiempoFundido));
    }

    IEnumerator TransicionMusica(AudioClip nuevaCancion, float tiempo)
    {
        float volumenInicial = audioSource.volume;

        // Bajar volumen
        for (float t = 0; t < tiempo; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(volumenInicial, 0f, t / tiempo);
            yield return null;
        }

        audioSource.clip = nuevaCancion;
        audioSource.Play();

        // Subir volumen
        for (float t = 0; t < tiempo; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, volumenInicial, t / tiempo);
            yield return null;
        }
    }
}
