using UnityEngine;
using TMPro;

public class EtiquetasFlechasNivel : MonoBehaviour
{
    [Header("4 textos arriba de cada flecha/silueta (Izq, Arriba, Abajo, Der)")]
    [SerializeField] private TMP_Text[] etiquetasCarriles = new TMP_Text[4];

    private void Start()
    {
        ActualizarEtiquetas();
    }

    public void ActualizarEtiquetas()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("EtiquetasFlechasNivel: No se encontró GameManager.Instance.");
            return;
        }

        KeyCode[] teclas = GameManager.Instance.ObtenerTeclasCarriles();

        for (int i = 0; i < etiquetasCarriles.Length && i < teclas.Length; i++)
        {
            if (etiquetasCarriles[i] != null)
            {
                etiquetasCarriles[i].text = GameManager.FormatearEtiquetaTecla(teclas[i]);
            }
        }
    }
}
