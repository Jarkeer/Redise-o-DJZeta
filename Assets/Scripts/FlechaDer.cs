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
        float mult = GameManager.Instance != null ? GameManager.Instance.speedMultiplier : 1f;
        speed = Mathf.Min(baseSpeed + speedIncreaseRate * Time.timeSinceLevelLoad, maxSpeed) * mult;
        transform.position += transform.up * speed * Time.deltaTime;
        adentro = (contador == 2);

        KeyCode tecla = GameManager.Instance != null ? GameManager.Instance.teclaDer : KeyCode.D;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(tecla))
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
