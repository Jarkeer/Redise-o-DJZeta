using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControladorCuenta : MonoBehaviour
{
    public int tiempo;
    public TextMeshProUGUI text;
    public Generadorr generador; // Referencia al Generadorr

    void Start()
    {
        // Pausar el juego al inicio
        Time.timeScale = 0f;
        // Si el Generadorr tiene audioSource, lo detenemos y nos aseguramos que no se reproduzca automáticamente
        if (generador != null && generador.audioSource != null)
        {
            generador.audioSource.Stop();
            generador.audioSource.playOnAwake = false;
        }
        StartCoroutine(Comienzo());
    }

    IEnumerator Comienzo() 
    {
        while(tiempo > 0) 
        {
            text.text=tiempo.ToString();
            yield return new WaitForSecondsRealtime(1f);
            tiempo--;
        }
        text.text = "¡VAMOS!";
        yield return new WaitForSecondsRealtime(1f);
        text.gameObject.SetActive(false);
        // Reanudar el juego
        Time.timeScale = 1f;
        // Iniciar la canción
        if (generador != null && generador.audioSource != null)
        {
            generador.audioSource.Play();
        }
        // Permitir la derrota después de que comience la canción
        if (generador != null && generador.barraProgreso != null)
        {
            generador.barraProgreso.PermitirDerrota();
        }
    }
}
