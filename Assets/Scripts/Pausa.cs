using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pausa : MonoBehaviour
{
    public GameObject menupausa;
    public bool juegopausado = false;
    public Generadorr generadorr;
    public Generadorr generadorr1;// Referencia al script que controla la m�sica
    public GameObject botonpausa;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegopausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Reanudar()
    {
        menupausa.SetActive(false);
        botonpausa.SetActive(true);
        Time.timeScale = 1;
        juegopausado = false;
        // Reanudar la m�sica
        if (generadorr != null && generadorr.audioSource != null)
        {
            generadorr.audioSource.UnPause();
            generadorr.musicaPausadaPorMenu = false;
        }
        if (generadorr1 != null && generadorr1.audioSource != null)
        {
            generadorr1.audioSource.UnPause();
            generadorr1.musicaPausadaPorMenu = false;
        }
    }

    public void Pausar()
    {
        menupausa.SetActive(true);
        botonpausa.SetActive(false);
        Time.timeScale = 0;
        juegopausado = true;
        // Pausar la m�sica
        if (generadorr != null && generadorr.audioSource != null)
        {
            generadorr.audioSource.Pause();
            generadorr.musicaPausadaPorMenu = true;
        }
        if (generadorr1 != null && generadorr1.audioSource != null)
        {
            generadorr1.audioSource.Pause();
            generadorr1.musicaPausadaPorMenu = true;
        }
    }

    public void Volver() => SceneManager.LoadScene(0);
}
