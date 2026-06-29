using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;

public class Dialogo : MonoBehaviour
{

    [Header("Elementos UI")]
    public GameObject panelDialogo;
    public GameObject texto;
    public TextMeshProUGUI textoDialogo;
    public GameObject Retrato_Henry;

    [Header("Configuración")]
    public float velocidadEscritura = 0.05f; // Qué tan rápido salen las letras
    public float tiempoMuerto = 0.9f;

    public IEnumerator EscribirMensajes(string[] mensajes)
    {
        panelDialogo.SetActive(true);
        texto.SetActive(true);
        Retrato_Henry.SetActive(true);
        // Recorremos cada mensaje de tu lista, uno por uno
        for (int i = 0; i < mensajes.Length; i++)
        {
            textoDialogo.text = "";

            // 1. Escribimos letra por letra
            foreach (char letra in mensajes[i].ToCharArray())
            {
                textoDialogo.text += letra;
                yield return new WaitForSeconds(velocidadEscritura);
            }

            // 2. Esperamos a que el jugador presione Espacio
            bool esperandoEspacio = true;
            while (esperandoEspacio)
            {
                // Si presiona espacio, rompemos el bucle infinito
                if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
                {
                    esperandoEspacio = false;
                }

                // yields null para no congelar el juego mientras esperamos
                yield return null;
            }

            // 3. El Tiempo Muerto (solo si NO es el último mensaje)
            if (i < mensajes.Length - 1)
            {
                textoDialogo.text = ""; // Limpiamos la caja
                yield return new WaitForSeconds(tiempoMuerto); // Esperamos tus 2 segundos
            }
        }
    }

    public void OcultarDialogo()
    {
        panelDialogo.SetActive(false);
        textoDialogo.text = "";
        Retrato_Henry.SetActive(false);
    }
}
