using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlechaDown : MonoBehaviour
{
    public float speed;
    public float maxSpeed = 10f; // Limite de velocidad
    public float speedIncreaseRate = 0.2f;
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

        KeyCode tecla = GameManager.Instance != null ? GameManager.Instance.teclaDown : KeyCode.S;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(tecla))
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
