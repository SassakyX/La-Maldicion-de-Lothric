using UnityEngine;
using UnityEngine.SceneManagement;

public class Controlador_Pausa : MonoBehaviour
{
    [Header("UI de Pausa")]
    public CanvasGroup canvasGroupPausa; 
    private bool juegoPausado = false;

    void Update()
    {
        // Detectamos si presiona Escape o la P
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        juegoPausado = true;
        Time.timeScale = 0f; 


        if (canvasGroupPausa != null)
        {
            canvasGroupPausa.alpha = 1f;
            canvasGroupPausa.interactable = true;
            canvasGroupPausa.blocksRaycasts = true;
        }
    }

    public void Reanudar()
    {
        juegoPausado = false;
        Time.timeScale = 1f; 


        if (canvasGroupPausa != null)
        {
            canvasGroupPausa.alpha = 0f;
            canvasGroupPausa.interactable = false;
            canvasGroupPausa.blocksRaycasts = false;
        }
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenúPrincipal");
    }
}