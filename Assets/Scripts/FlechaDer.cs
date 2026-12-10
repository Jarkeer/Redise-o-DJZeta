using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlechaDer : MonoBehaviour
{
    public float speed;
    public float speedIncreaseRate = 0.2f;
    public float maxSpeed = 10f; // Limite de velocidad
    private float baseSpeed;
    public int contador = 0;
    public bool adentro = false;
    private Generadorr generador;
    private Player player;

    void Start()
    {
        generador = FindObjectOfType<Generadorr>();
        baseSpeed = speed;
    }

    void Update()
    {
        speed = Mathf.Min(baseSpeed + speedIncreaseRate * Time.timeSinceLevelLoad, maxSpeed);
        transform.position += transform.up * speed * Time.deltaTime;
        adentro = (contador == 2);

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (adentro || contador == 1)
            {
                player.AddScore(1);
                Destroy(gameObject);
            }
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            player = collision.gameObject.GetComponent<Player>();
            contador++;
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            player = null;
            contador--;
        }
    }
}
