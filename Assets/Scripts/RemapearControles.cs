using UnityEngine;
using TMPro;

public class RemapearControles : MonoBehaviour
{
    public GameObject panelOpciones;   // PanelOpciones (para volver)
    public GameObject panelRemapear;   // Este subpanel

    public TextMeshProUGUI txtIzq;
    public TextMeshProUGUI txtDown;
    public TextMeshProUGUI txtUp;
    public TextMeshProUGUI txtDer;

    public static bool estaRemapeando = false;
    private string direccionActual = "";

    private void OnEnable()
    {
        ActualizarTextos();
    }

    public void AbrirSubmenu()
    {
        if (panelOpciones != null) panelOpciones.SetActive(false);
        if (panelRemapear != null) panelRemapear.SetActive(true);
        ActualizarTextos();
    }

    public void VolverAOpciones()
    {
        estaRemapeando = false;
        direccionActual = "";
        if (panelRemapear != null) panelRemapear.SetActive(false);
        if (panelOpciones != null) panelOpciones.SetActive(true);
    }

    // Conectar a los 4 botones pasando: "Izq", "Down", "Up" o "Der"
    public void IniciarRemapeo(string direccion)
    {
        if (estaRemapeando) return;

        estaRemapeando = true;
        direccionActual = direccion;
        MostrarEsperando(direccion);
    }

    public void RestablecerPorDefecto()
    {
        if (GameManager.Instance == null) return;
        estaRemapeando = false;
        direccionActual = "";
        GameManager.Instance.RestablecerTeclas();
        ActualizarTextos();
    }

    private void OnGUI()
    {
        if (!estaRemapeando) return;

        Event e = Event.current;
        if (e != null && e.isKey && e.type == EventType.KeyDown && e.keyCode != KeyCode.None)
        {
            // Escape cancela sin cambiar la tecla
            if (e.keyCode != KeyCode.Escape && GameManager.Instance != null)
            {
                GameManager.Instance.SetTecla(direccionActual, e.keyCode);
            }

            estaRemapeando = false;
            direccionActual = "";
            ActualizarTextos();
        }
    }

    private void MostrarEsperando(string dir)
    {
        if (dir == "Izq" && txtIzq != null) txtIzq.text = "...";
        if (dir == "Down" && txtDown != null) txtDown.text = "...";
        if (dir == "Up" && txtUp != null) txtUp.text = "...";
        if (dir == "Der" && txtDer != null) txtDer.text = "...";
    }

    private void ActualizarTextos()
    {
        if (GameManager.Instance == null) return;

        if (txtIzq != null) txtIzq.text = GameManager.Instance.teclaIzq.ToString();
        if (txtDown != null) txtDown.text = GameManager.Instance.teclaDown.ToString();
        if (txtUp != null) txtUp.text = GameManager.Instance.teclaUp.ToString();
        if (txtDer != null) txtDer.text = GameManager.Instance.teclaDer.ToString();
    }
}