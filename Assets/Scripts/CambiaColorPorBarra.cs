using System.Collections.Generic;
using UnityEngine;

public class CambiaColorPorBarra : MonoBehaviour
{
    [Tooltip("Lista de objetos cuyos sprites cambiarán")] 
    public List<GameObject> objetosACambiarSprite;
    [Tooltip("Lista de sprites posibles (asignar en inspector)")]
    public List<Sprite> spritesAleatorios;
    [Tooltip("Valor máximo de la barra")]
    public float barraMaxima = 100f;
    [Tooltip("Cuánto aumenta la barra por acción")]
    public float incremento = 10f;

    private float barraProgreso = 0f;

    void Update()
    {
        CambiarSpritesPorBarra();
    }

    // Llama a este método para aumentar el progreso y actualizar sprites
    public void AumentarBarra()
    {
        barraProgreso = Mathf.Min(barraProgreso + incremento, barraMaxima);
    }

    // Llama a este método para penalizar (reducir progreso)
    public void PenalizarBarra(float cantidad)
    {
        barraProgreso = Mathf.Max(barraProgreso - cantidad, 0);
    }

    private void CambiarSpritesPorBarra()
    {
        if (objetosACambiarSprite == null || objetosACambiarSprite.Count == 0 || spritesAleatorios == null || spritesAleatorios.Count == 0)
            return;

        int cantidadACambiar = Mathf.FloorToInt((barraProgreso / barraMaxima) * objetosACambiarSprite.Count);

        for (int i = 0; i < objetosACambiarSprite.Count; i++)
        {
            var sr = objetosACambiarSprite[i].GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (i < cantidadACambiar)
                {
                    sr.sprite = spritesAleatorios[Random.Range(0, spritesAleatorios.Count)];
                }
            }
        }
    }
}
