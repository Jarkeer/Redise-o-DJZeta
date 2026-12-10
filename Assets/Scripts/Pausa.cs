using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Pausa : MonoBehaviour
{
    public GameObject menupausa;
    public GameObject menuOpciones; // Nuevo subpanel de opciones
    public GameObject botonpausa;
    public bool juegopausado = false;

    public Generadorr generadorr;
    public Generadorr generadorr1;

    // Controles de velocidad en el panel de opciones
    public Slider sliderVelocidad;
    public TextMeshProUGUI textoVelocidad;

    private void Start()
    {
        if (menuOpciones != null)
            menuOpciones.SetActive(false);

        // Sincronizar el Slider con la velocidad actual guardada
        if (sliderVelocidad != null && GameManager.Instance != null)
        {
            sliderVelocidad.minValue = 0.5f;
            sliderVelocidad.maxValue = 2.0f;
            sliderVelocidad.value = GameManager.Instance.speedMultiplier;
            ActualizarTextoVelocidad(sliderVelocidad.value);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuOpciones != null && menuOpciones.activeSelf)
            {
                CerrarOpciones();
            }
            else if (juegopausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void AbrirOpciones()
    {
        menupausa.SetActive(false);
        if (menuOpciones != null)
            menuOpciones.SetActive(true);

        if (sliderVelocidad != null && GameManager.Instance != null)
        {
            sliderVelocidad.value = GameManager.Instance.speedMultiplier;
            ActualizarTextoVelocidad(sliderVelocidad.value);
        }
    }

    public void CerrarOpciones()
    {
        if (menuOpciones != null)
            menuOpciones.SetActive(false);
        menupausa.SetActive(true);
    }

    public void CambiarVelocidad(float nuevaVelocidad)
    {
        // Redondear a pasos de 0.05 para que se vea limpio (ej. 0.75, 0.80, 1.00)
        float valorLimpio = Mathf.Round(nuevaVelocidad * 20f) / 20f;

        if (GameManager.Instance != null)
            GameManager.Instance.SetSpeedMultiplier(valorLimpio);

        ActualizarTextoVelocidad(valorLimpio);
    }

    private void ActualizarTextoVelocidad(float valor)
    {
        if (textoVelocidad != null)
            textoVelocidad.text = $"Velocidad: x{valor:0.00}";
    }

    public void Reanudar()
    {
        menupausa.SetActive(false);
        if (menuOpciones != null)
            menuOpciones.SetActive(false);

        botonpausa.SetActive(true);
        Time.timeScale = 1;
        juegopausado = false;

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
        if (menuOpciones != null)
            menuOpciones.SetActive(false);

        botonpausa.SetActive(false);
        Time.timeScale = 0;
        juegopausado = true;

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

    public void Volver()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}