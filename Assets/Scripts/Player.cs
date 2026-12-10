using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    public int combo = 1;
    public float barraProgreso = 0f;
    public float barraMaxima = 100f;

    public TextMeshProUGUI scoreText; // Assign in inspector
    public TextMeshProUGUI comboText; // Nuevo texto en la UI
    public SpriteRenderer sr;
    public Sprite s1, s2;

    public int contador = 0;
    public bool adentro = false;
    private bool hit = false;
    public float hitTimer = 0;

    void Start()
    {
        sr = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        UpdateScoreText();
    }

    void Update()
    {
        adentro = (contador == 2);

        if (hit)
        {
            hitTimer += Time.deltaTime;
            if (hitTimer >= 0.2f)
            {
                hitTimer = 0f;
                hit = false;
                sr.sprite = s1;
            }
        }
    }

    public void AddScore(int amount)
    {
        GameManager.Instance.AddScore(amount * combo);
        GameManager.Instance.score = Mathf.Max(0, GameManager.Instance.score);
        barraProgreso = Mathf.Min(barraProgreso + 10, barraMaxima);
        combo++;
        sr.sprite = s2;
        hit = true;
        hitTimer += Time.deltaTime;
        UpdateScoreText();
    }

    public void Penalizar()
    {
        combo = 0;
        GameManager.Instance.AddScore(-10);
        if (GameManager.Instance.score < 0) GameManager.Instance.score = 0;
        Debug.Log("Penalizaci�n aplicada: combo reiniciado y score reducido.");
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = $"Puntaje: {GameManager.Instance.score}";

        if (comboText != null)
            comboText.text = $"Combo x{combo}";
    }
}

