using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuControlesPreset : MonoBehaviour
{
    [Header("Texto que muestra la configuración actual (ej: D - F - J - K)")]
    [SerializeField] private TMP_Text textoEsquemaActual;

    [Header("Botones de preset")]
    [SerializeField] private Button btnDFJK;
    [SerializeField] private Button btnQWER;
    [SerializeField] private Button btnWASD;
    [SerializeField] private Button btnASDF;
    [SerializeField] private Button btnFlechas;

    private void OnEnable()
    {
        ActualizarVisual();
    }

    public void ElegirDFJK()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AplicarPreset("DFJK");
        ActualizarVisual();
    }

    public void ElegirQWER()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AplicarPreset("QWER");
        ActualizarVisual();
    }

    public void ElegirWASD()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AplicarPreset("WASD");
        ActualizarVisual();
    }

    public void ElegirASDF()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AplicarPreset("ASDF");
        ActualizarVisual();
    }

    public void ElegirFlechas()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AplicarPreset("Flechas");
        ActualizarVisual();
    }

    public void RestablecerPorDefecto()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestablecerTeclas();
        ActualizarVisual();
    }

    private void ActualizarVisual()
    {
        if (GameManager.Instance == null) return;

        // t[0] = Izq, t[1] = Arriba, t[2] = Abajo, t[3] = Derecha
        KeyCode[] t = GameManager.Instance.ObtenerTeclasCarriles();
        string l0 = GameManager.FormatearEtiquetaTecla(t[0]);
        string l1 = GameManager.FormatearEtiquetaTecla(t[1]);
        string l2 = GameManager.FormatearEtiquetaTecla(t[2]);
        string l3 = GameManager.FormatearEtiquetaTecla(t[3]);

        if (textoEsquemaActual != null)
            textoEsquemaActual.text = $"Teclas: {l0}  {l1}  {l2}  {l3}";

        bool esDFJK = t[0] == KeyCode.D && t[1] == KeyCode.F && t[2] == KeyCode.J && t[3] == KeyCode.K;
        bool esQWER = t[0] == KeyCode.Q && t[1] == KeyCode.W && t[2] == KeyCode.E && t[3] == KeyCode.R;
        bool esWASD = t[0] == KeyCode.A && t[1] == KeyCode.W && t[2] == KeyCode.S && t[3] == KeyCode.D;
        bool esASDF = t[0] == KeyCode.A && t[1] == KeyCode.S && t[2] == KeyCode.D && t[3] == KeyCode.F;
        bool esFlechas = t[0] == KeyCode.LeftArrow && t[1] == KeyCode.UpArrow &&
                         t[2] == KeyCode.DownArrow && t[3] == KeyCode.RightArrow;

        if (btnDFJK != null) btnDFJK.interactable = !esDFJK;
        if (btnQWER != null) btnQWER.interactable = !esQWER;
        if (btnWASD != null) btnWASD.interactable = !esWASD;
        if (btnASDF != null) btnASDF.interactable = !esASDF;
        if (btnFlechas != null) btnFlechas.interactable = !esFlechas;
    }
}