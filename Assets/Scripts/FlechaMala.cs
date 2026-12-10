using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlechaMala : MonoBehaviour
{
    public float speed;
    public float maxSpeed = 10f;
    public float speedIncreaseRate = 0.2f;
    private float baseSpeed;
    private int contador = 0;
    private bool adentro = false;

    public KeyCode teclaMala; // Asignar desde el generador (o Inspector)
    public Vector2 direction = Vector2.up; // Direcci�n de movimiento configurable

    private Player jugador;
    public Generadorr generador;


    void Start()
    {
        baseSpeed = speed;
        jugador = FindObjectOfType<Player>();
        generador = FindObjectOfType<Generadorr>();

    }

    void Update()
    {
        float mult = GameManager.Instance != null ? GameManager.Instance.speedMultiplier : 1f;
        speed = Mathf.Min(baseSpeed + speedIncreaseRate * Time.timeSinceLevelLoad, maxSpeed) * mult;
        transform.Translate(direction.normalized * speed * Time.deltaTime);

        adentro = contador >= 1;

        if (teclaMala != KeyCode.None && Input.GetKeyDown(teclaMala) && adentro)
        {
            Debug.Log("FlechaMala: tecla presionada " + teclaMala);
            jugador.Penalizar();
            generador.Penalizar();
            Destroy(gameObject);
        }
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            contador++;
        }
        // Si colisiona con la casilla enemiga (tag "flechaenemiga"), resta a la barra y destruye la flecha
        if (collision.gameObject.tag == "FlechaEnemigo")
        {
            if (generador != null && generador.barraProgreso != null)
            {
                int currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
                if (currentScene == 3) // Nivel 3
                {
                    // Solo resta uno en nivel 3
                    generador.barraProgreso.RestarProgreso(generador.infectados - 1);
                }
                else
                {
                    // Comportamiento original fuera de nivel 3
                    generador.barraProgreso.RestarProgreso(generador.infectados - 1);
                }
            }
            Debug.Log("FlechaMala: penalizaci�n por colisi�n con casilla enemiga");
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


