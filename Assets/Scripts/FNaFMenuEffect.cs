using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FNaFMenuEffect : MonoBehaviour
{
    [Header("Imágenes de Portada")]
    public Image imagenFondo;
    public Sprite portadaNormal;   // Humanos
    public Sprite portadaZombi;    // Zombis

    [Header("Efecto de Estática (Opcional)")]
    public Image imagenEstatica;
    public Sprite[] framesEstatica; // Pon 3 o 4 imágenes de ruido TV aquí
    [Range(0f, 1f)] public float opacidadNormalEstatica = 0.06f;
    [Range(0f, 1f)] public float opacidadGlitchEstatica = 0.35f;

    [Header("Configuración de Tiempos (Segundos)")]
    public float tiempoMinimoNormal = 2.5f;
    public float tiempoMaximoNormal = 7.0f;
    public float duracionMinimaZombi = 0.08f;
    public float duracionMaximaZombi = 0.25f;

    [Header("Efecto de Vibración / Glitch")]
    public float intensidadDesplazamiento = 15f; // Píxeles que se mueve al hacer glitch

    [Header("Audio (Opcional)")]
    public AudioSource audioSource;
    public AudioClip sonidoGlitch;

    private RectTransform rectFondo;
    private Vector2 posicionOriginal;

    void Start()
    {
        if (imagenFondo != null)
        {
            imagenFondo.sprite = portadaNormal;
            rectFondo = imagenFondo.GetComponent<RectTransform>();
            posicionOriginal = rectFondo.anchoredPosition;
        }

        // Iniciamos las dos rutinas en paralelo
        StartCoroutine(RutinaCambioFNaF());
        if (imagenEstatica != null && framesEstatica.Length > 0)
        {
            StartCoroutine(RutinaEstatica());
        }
    }

    // Rutina que alterna entre humanos y zombis como en FNaF
    IEnumerator RutinaCambioFNaF()
    {
        while (true)
        {
            // 1. Estado Normal (Humanos)
            imagenFondo.sprite = portadaNormal;
            rectFondo.anchoredPosition = posicionOriginal;
            CambiarOpacidadEstatica(opacidadNormalEstatica);

            float espera = Random.Range(tiempoMinimoNormal, tiempoMaximoNormal);
            yield return new WaitForSeconds(espera);

            // 2. Estado Glitch / Zombi (Puede hacer 1 o 2 parpadeos rápidos seguidos)
            int cantidadParpadeos = Random.Range(1, 3);

            for (int i = 0; i < cantidadParpadeos; i++)
            {
                imagenFondo.sprite = portadaZombi;
                CambiarOpacidadEstatica(opacidadGlitchEstatica);

                // Desplaza ligeramente la imagen para simular fallo de señal
                float offsetX = Random.Range(-intensidadDesplazamiento, intensidadDesplazamiento);
                float offsetY = Random.Range(-intensidadDesplazamiento / 2f, intensidadDesplazamiento / 2f);
                rectFondo.anchoredPosition = posicionOriginal + new Vector2(offsetX, offsetY);

                // Reproduce sonido de estática/interferencia si está asignado
                if (audioSource != null && sonidoGlitch != null && i == 0)
                {
                    audioSource.PlayOneShot(sonidoGlitch, 0.5f);
                }

                float duracionZombi = Random.Range(duracionMinimaZombi, duracionMaximaZombi);
                yield return new WaitForSeconds(duracionZombi);

                // Vuelve brevemente a la normalidad entre parpadeos
                imagenFondo.sprite = portadaNormal;
                rectFondo.anchoredPosition = posicionOriginal;
                CambiarOpacidadEstatica(opacidadNormalEstatica);

                if (cantidadParpadeos > 1)
                {
                    yield return new WaitForSeconds(Random.Range(0.05f, 0.12f));
                }
            }
        }
    }

    // Rutina que anima el ruido de TV constantemente
    IEnumerator RutinaEstatica()
    {
        int indice = 0;
        while (true)
        {
            imagenEstatica.sprite = framesEstatica[indice];
            indice = (indice + 1) % framesEstatica.Length;

            // Cambia el frame de estática unas 20 veces por segundo
            yield return new WaitForSeconds(0.05f);
        }
    }

    void CambiarOpacidadEstatica(float alpha)
    {
        if (imagenEstatica != null)
        {
            Color c = imagenEstatica.color;
            c.a = alpha;
            imagenEstatica.color = c;
        }
    }
}