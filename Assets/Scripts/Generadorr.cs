using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class Generadorr : MonoBehaviour
{
    public GameObject[] flechas; // Arrow prefabs
    public Transform[] spawnPositions; // 4 positions for arrows
    public AudioSource audioSource; // Reference to the music
    public TextMeshProUGUI scoreText; // Assign in inspector
    public int infectados = 0;
    public int flechasAcertadas = 0;
    public int flechasPorInfectado = 5;
    public Barra barraProgreso;
    private float[] spectrum = new float[64]; // Spectrum data
    private float[] bassHistory = new float[43]; // For moving average of bass
    private int bassIndex = 0;
    private float tiempospawn;
    public float comienzotiempo;
    public float beatSensitivity = 1.3f; // How much above average to count as a beat
    private float prevBass = 0f; // For peak detection
    private bool wasAboveAvg = false; // To avoid double triggers
    private float elapsedTime = 0f; // Tiempo transcurrido
    public float spawnSpeedIncreaseRate = 0.05f; // Cuánto disminuye el tiempo de spawn por segundo
    public float minComienzoTiempo = 0.2f; // Tiempo mínimo entre spawns
    public float beatSensitivityIncreaseRate = 0.01f; // Cuánto aumenta la sensibilidad por segundo
    public float maxBeatSensitivity = 2.0f; // Sensibilidad máxima
    public SistemaIntentos sistemaIntentos;

    public bool musicaPausadaPorMenu = false; // Indica si la música está pausada por el menú

    //Racha
    private int combo = 0;
    private int maxCombo = 0;
    private int scoreMultiplier = 1;

    //Flechas
    public GameObject[] flechasBuenas; // Flechas correctas (Izq, Der, Up, Down)
    public GameObject[] flechasMalas;  // Flechas enemigas (rojas)

    public float chanceMala = 0.2f; // Probabilidad de flecha mala (editable en Inspector)
 

    void Start()
    {
        // Eliminar cualquier reproducción automática
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.playOnAwake = false;
        }
        for (int i = 0; i < bassHistory.Length; i++)
            bassHistory[i] = 0f;
        UpdateScoreText();
        UpdateSpeedText();
    }

    public GameObject flechaMalaPrefab; // Prefab de la flecha mala

    public void Penalizar()
    {
        combo = 1;
        scoreMultiplier = 1;
        GameManager.Instance.AddScore(-10); // Restar 10 puntos pero sin ir bajo cero

        infectados = Mathf.Max(0, infectados - 1); // Retrocede el progreso

        if (barraProgreso != null)
            barraProgreso.RestarProgreso(infectados);
       

        UpdateScoreText(); // Actualiza texto en pantalla

        Debug.Log("Penalización aplicada: combo reiniciado, score reducido y progreso disminuido.");
    }


    void Update()
    {
        

        if (audioSource != null && !audioSource.isPlaying && !musicaPausadaPorMenu)
        {
            if (barraProgreso != null)
            {
                barraProgreso.RevisarFinCancion();
                return;
            }
        }

        elapsedTime += Time.deltaTime;
        comienzotiempo = Mathf.Max(minComienzoTiempo, comienzotiempo - spawnSpeedIncreaseRate * Time.deltaTime);
        beatSensitivity = Mathf.Min(maxBeatSensitivity, beatSensitivity + beatSensitivityIncreaseRate * Time.deltaTime);

        if (audioSource == null || spawnPositions == null || spawnPositions.Length < 4)
        {
            Debug.LogWarning("AudioSource or spawnPositions not set correctly.");
            return;
        }

        if (!audioSource.isPlaying)
        {
            if (!musicaPausadaPorMenu)
                Debug.LogWarning("AudioSource is not playing.");
            return;
        }

        audioSource.GetSpectrumData(spectrum, 0, FFTWindow.Rectangular);

        float bass = 0f;
        for (int i = 0; i < 8; i++)
            bass += spectrum[i];
        bass /= 8f;

        float avgBass = 0f;
        for (int i = 0; i < bassHistory.Length; i++)
            avgBass += bassHistory[i];
        avgBass /= bassHistory.Length;

        bassHistory[bassIndex] = bass;
        bassIndex = (bassIndex + 1) % bassHistory.Length;

        Debug.Log($"Bass: {bass:F4}, AvgBass: {avgBass:F4}");

        bool isPeak = bass > prevBass && bass > avgBass * beatSensitivity && !wasAboveAvg && tiempospawn <= 0;

        if (isPeak)
        {
            int idx = Mathf.Min(spawnPositions.Length, flechasBuenas.Length);
            int arrowIdx = Random.Range(0, idx);
            Vector3 spawnPos = spawnPositions[arrowIdx].position;

            GameObject flechaAInstanciar;
            float rand = Random.value;
            if (rand < chanceMala && flechasMalas != null && flechasMalas.Length > arrowIdx)
            {
                flechaAInstanciar = flechasMalas[arrowIdx];
                Debug.Log("Flecha MALA generada en posición " + arrowIdx);
            }
            else
            {
                flechaAInstanciar = flechasBuenas[arrowIdx];
                Debug.Log("Flecha BUENA generada en posición " + arrowIdx);
            }

            Instantiate(flechaAInstanciar, spawnPos, Quaternion.identity);
            tiempospawn = comienzotiempo;
            wasAboveAvg = true;
        }
        else
        {
            tiempospawn -= Time.deltaTime;
            if (bass < avgBass * beatSensitivity)
                wasAboveAvg = false;
        }

        prevBass = bass;
    }

    public void AddScore(int baseAmount)
    {
        if (baseAmount > 0)
        {
            combo++;
            if (combo > maxCombo)
                maxCombo = combo;

            UpdateMultiplier();

            int amount = baseAmount * scoreMultiplier;
            GameManager.Instance.AddScore(amount);
            flechasAcertadas++;

            if (flechasAcertadas % flechasPorInfectado == 0)
            {
                infectados++;
                if (barraProgreso != null)
                    barraProgreso.SetProgreso(infectados);
            }
        }
        else if (baseAmount < 0)
        {
            combo = 0;
            scoreMultiplier = 1;
            infectados = Mathf.Max(0, infectados - 1);
            if (barraProgreso != null)
                barraProgreso.RestarProgreso(infectados);
            GameManager.Instance.AddScore(baseAmount); // <--- AQUI SE AGREGA LA RESTA DE SCORE
        }

        UpdateScoreText();
        UpdateSpeedText();
    }

    private void UpdateMultiplier()
    {
        scoreMultiplier = 1 + (combo / 10);
    }

    public TextMeshProUGUI comboText;
    public TextMeshProUGUI speedText; // Opcional: texto en el HUD para mostrar la velocidad
    public KeyCode teclaCambiarVelocidad = KeyCode.V; // Tecla para cambiar multiplicador
    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = $"Puntaje:{GameManager.Instance.score}";

        if (comboText != null)
            comboText.text = $"Combo:(x{scoreMultiplier})";
    }

    private void UpdateSpeedText()
    {
        if (speedText != null && GameManager.Instance != null)
            speedText.text = $"Vel: x{GameManager.Instance.speedMultiplier:0.##}";
    }
}
