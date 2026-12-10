using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using UnityEngine.SceneManagement; // Agregado para el cambio de escena

public class Barra : MonoBehaviour
{
    public int totalEventos = 8;
    public Image barra;
    public SistemaIntentos sistemaIntentos;
    public float maxInfectados = 10f; // Ahora configurable desde el inspector
    public TextMeshProUGUI textobarra;

    // Objetos a destruir e instanciar cada 20%
    [Tooltip("Objetos a destruir cada 20% de la barra")]
    public List<GameObject> objetosADestruir;
    [Tooltip("Prefabs a instanciar en la misma posición")]
    public List<GameObject> prefabsAInstanciar;

    [Tooltip("Porcentaje inicial de la barra (0 a 1)")]
    [Range(0f, 1f)]
    public float porcentajeInicial = 0f;

    private int eventosDisparados = 0; // Controla cuántos eventos de 20% ya se ejecutaron
    private bool canLose = false; // Solo se puede perder después de que comience la canción

    // Recibe el TextMeshProUGUI como parámetro
    public void SetTextoBarra(TextMeshProUGUI texto)
    {
        textobarra = texto;
    }

    public void SetProgreso(int infectados)
    {
        barra.fillAmount = Mathf.Clamp01((float)infectados / maxInfectados);
        if (textobarra != null)
            textobarra.text = (Convert.ToInt32(100 * barra.fillAmount)).ToString();

        // --- NUEVO: Evento cada 20% ---
       
        int eventoActual = Mathf.FloorToInt(barra.fillAmount * totalEventos);
        while (eventosDisparados < eventoActual && eventosDisparados < objetosADestruir.Count && eventosDisparados < prefabsAInstanciar.Count)
        {
            GameObject obj = objetosADestruir[eventosDisparados];
            GameObject prefab = prefabsAInstanciar[eventosDisparados];
            if (obj != null && prefab != null)
            {
                Vector3 pos = obj.transform.position;
                Quaternion rot = obj.transform.rotation;
                Destroy(obj);
                Instantiate(prefab, pos, rot);
            }
            eventosDisparados++;
        }
        // --- FIN NUEVO ---

        if (barra.fillAmount >= 1f)
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            if (currentScene == 1) // Nivel 1
            {
                SceneManager.LoadScene(2); // Ir al nivel 2 (escena 2)
            }
            else if (currentScene == 3) // Nivel 2
            {
                SceneManager.LoadScene(4); // Ir al nivel 3 (escena 3)
            }
            else if (currentScene == 5)  // Nivel 3
            {
                SceneManager.LoadScene(6); // Ir al nivel 4 (escena 4)
            }
            else if (currentScene == 5)  // Nivel 4
            {
                SceneManager.LoadScene(6); // Ir al nivel 4 (escena 4)
            }
            else
            {
                SceneManager.LoadScene(6); // Por defecto
            }
        }
    }

    public void RestarProgreso(int infectados)
    {
        barra.fillAmount = Mathf.Clamp01((float)infectados / maxInfectados);
        if (textobarra != null)
            textobarra.text = (Convert.ToInt32(100 * barra.fillAmount)).ToString();

        // --- NUEVO: Revertir sprites al retroceder la barra ---
        int eventoActual = Mathf.FloorToInt(barra.fillAmount * totalEventos);
        while (eventosDisparados > eventoActual && eventosDisparados > 0)
        {
            int idx = eventosDisparados - 1;
            // Instanciar el prefab de humano en la posición del objeto destruido
            if (prefabsAInstanciar.Count > idx && objetosADestruir.Count > idx && objetosADestruir[idx] != null)
            {
                GameObject prefabHumano = prefabsAInstanciar[idx];
                Vector3 pos = objetosADestruir[idx].transform.position;
                Quaternion rot = objetosADestruir[idx].transform.rotation;
                // Destruir el objeto actual
                Destroy(objetosADestruir[idx]);
                // Instanciar el humano
                Instantiate(prefabHumano, pos, rot);
            }
            eventosDisparados--;
        }
        // --- FIN NUEVO ---

        // Registrar fallo en las "X" de intentos
        if (sistemaIntentos != null)
            sistemaIntentos.RegistrarFallo();
    }

    public void PermitirDerrota()
    {
        canLose = true;
    }

    public void RevisarFinCancion()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        if (barra.fillAmount >= 0.5f)
        {
            if (currentScene == 1) // Nivel 1
            {
                SceneManager.LoadScene(2); // Ir al nivel 2 (escena 2)
            }
            else if (currentScene == 3) // Nivel 2
            {
                SceneManager.LoadScene(4); // Ir al nivel 3 (escena 3)
            }
            else if (currentScene == 5)  // Nivel 3
            {
                SceneManager.LoadScene(6); // Ir al nivel 4 (escena 4)
            }
            else if (currentScene == 5)  // Nivel 4
            {
                SceneManager.LoadScene(6); // Ir al nivel 4 (escena 4)
            }

            
        }
        else if (canLose)
        {
            SceneManager.LoadScene(7); // Escena de derrota (game over) solo si se permite perder
        }
    }

    void Start()
    {
        // Inicializa la barra en el porcentaje definido desde el inspector
        barra.fillAmount = porcentajeInicial;
        if (textobarra != null)
            textobarra.text = (Convert.ToInt32(100 * barra.fillAmount)).ToString();
        // Si el porcentaje inicial no es 0, calcula los eventos disparados
        eventosDisparados = Mathf.FloorToInt(barra.fillAmount * totalEventos);
    }

    // Update is called once per frame
    void Update()
    {
        // Ya no se actualiza por tiempo, solo por infectados
       if (Input.GetKeyDown(KeyCode.Tab))
        {
            // Llenar la barra usando el método estándar con el máximo de infectados
            SetProgreso((int)maxInfectados);
        }
      
    }
}
