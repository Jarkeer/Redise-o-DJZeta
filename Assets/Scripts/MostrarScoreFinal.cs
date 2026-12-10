using UnityEngine;
using TMPro;

public class MostrarScoreFinal : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        if (scoreText != null && GameManager.Instance != null)
        {
            scoreText.text = "Puntaje final: " + GameManager.Instance.score;
        }
    }
}
