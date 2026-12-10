using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlecchaEnemigo : MonoBehaviour
{
    public float speed;
    public float maxSpeed = 10f;
    public float speedIncreaseRate = 0.2f;
    private float baseSpeed;
    private int contador = 0;
    private bool adentro = false;

    public KeyCode teclaMala = KeyCode.None; // Asignar desde el generador o Inspector
    public Vector2 direction = Vector2.up;

    private Generadorr generador;

    void Start()
    {
        baseSpeed = speed;
        generador = FindObjectOfType<Generadorr>();
    }

    void Update()
    {
        float mult = GameManager.Instance != null ? GameManager.Instance.speedMultiplier : 1f;
        speed = Mathf.Min(baseSpeed + speedIncreaseRate * Time.timeSinceLevelLoad, maxSpeed) * mult;
        transform.Translate(direction.normalized * speed * Time.deltaTime);
        adentro = contador >= 1;

        // Puede configurarse para cualquier tecla, pero por defecto usa espacio
        if ((teclaMala == KeyCode.None && Input.GetKeyDown(KeyCode.Space) && adentro) ||
            (teclaMala != KeyCode.None && Input.GetKeyDown(teclaMala) && adentro))
        {
            if (generador != null && generador.barraProgreso != null)
            {
                // Resta 1 a la barra de progreso
                generador.barraProgreso.RestarProgreso(generador.infectados - 1);
            }
            Debug.Log("FlecchaEnemigo: penalizaci�n directa a la barra");
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            contador++;
        }
        // Si colisiona con la casilla enemigo (tag "flechaenemigo"), resta a la barra y destruye la flecha
        if (collision.gameObject.tag == "flechaenemigo")
        {
            if (generador != null && generador.barraProgreso != null)
            {
                generador.barraProgreso.RestarProgreso(generador.infectados - 1);
            }
            Debug.Log("FlecchaEnemigo: penalizaci�n por colisi�n con casilla enemigo");
            Destroy(gameObject);
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            contador--;
        }
    }
}
