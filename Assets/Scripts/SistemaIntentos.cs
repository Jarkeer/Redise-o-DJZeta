using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SistemaIntentos : MonoBehaviour
{
    [Header("Configuración de intentos")]
    public int maxIntentos = 3;
    public int escenaDerrota = 7; // Misma escena de Game Over que usa Barra.cs

    [Header("Imágenes de las 3 'X' en el Canvas")]
    public Image[] iconosX; // Arrastra aquí X1, X2 y X3 en orden

    [Header("Colores de feedback")]
    public Color colorSinFallo = new Color(0.2f, 0.2f, 0.2f, 0.35f); // Oscuro/apagado
    public Color colorFallo = Color.white; // Blanco para mostrar el sprite rojo original al 100%

    private int fallosActuales = 0;

    void Start()
    {
        ActualizarVisuales();
    }

    public void RegistrarFallo()
    {
        if (fallosActuales >= maxIntentos) return;

        fallosActuales++;
        ActualizarVisuales();

        if (fallosActuales >= maxIntentos)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(escenaDerrota);
        }
    }

    public void ReiniciarIntentos()
    {
        fallosActuales = 0;
        ActualizarVisuales();
    }

    private void ActualizarVisuales()
    {
        if (iconosX == null) return;

        for (int i = 0; i < iconosX.Length; i++)
        {
            if (iconosX[i] != null)
            {
                iconosX[i].color = (i < fallosActuales) ? colorFallo : colorSinFallo;
            }
        }
    }
}