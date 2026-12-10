using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Escena : MonoBehaviour
{
    public Generadorr generador;
    public int contador = 0;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // Generadorr generador = FindObjectOfType<Generadorr>();
        if (collision.gameObject.tag == "Flecha") 
        {
            if (generador != null)
            {
                generador.AddScore(-1); // Resta 1 punto
                contador++;
                Destroy(collision.gameObject); // Destruye la flecha al colisionar
                // Solo suma 1 vez por flecha
                if (contador == 5)  
                {
                    SceneManager.LoadScene(7);
                }
            }
        }
        else if (collision.gameObject.tag == "FlechaMala")
        {
            Destroy(collision.gameObject);
            if (generador != null)
                generador.AddScore(+1);
            contador=0;
        }
    }
}
