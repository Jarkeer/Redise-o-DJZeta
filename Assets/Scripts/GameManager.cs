using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;

    // Multiplicador de velocidad
    public float speedMultiplier = 1.0f;

    // Orden lineal de izquierda a derecha por defecto (D, F, J, K):
    // Carril 0: Izquierda | Carril 1: Arriba | Carril 2: Abajo | Carril 3: Derecha
    public const KeyCode DEFAULT_IZQ = KeyCode.D;
    public const KeyCode DEFAULT_UP = KeyCode.F;
    public const KeyCode DEFAULT_DOWN = KeyCode.J;
    public const KeyCode DEFAULT_DER = KeyCode.K;

    // Teclas configurables
    public KeyCode teclaIzq = DEFAULT_IZQ;
    public KeyCode teclaUp = DEFAULT_UP;
    public KeyCode teclaDown = DEFAULT_DOWN;
    public KeyCode teclaDer = DEFAULT_DER;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CargarConfiguracion();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void CargarConfiguracion()
    {
        speedMultiplier = PlayerPrefs.GetFloat("VelocidadFlechas", 1.0f);
        teclaIzq = (KeyCode)PlayerPrefs.GetInt("TeclaIzq", (int)DEFAULT_IZQ);
        teclaUp = (KeyCode)PlayerPrefs.GetInt("TeclaUp", (int)DEFAULT_UP);
        teclaDown = (KeyCode)PlayerPrefs.GetInt("TeclaDown", (int)DEFAULT_DOWN);
        teclaDer = (KeyCode)PlayerPrefs.GetInt("TeclaDer", (int)DEFAULT_DER);
    }

    public void SetSpeedMultiplier(float value)
    {
        speedMultiplier = Mathf.Clamp(value, 0.5f, 2.0f);
        PlayerPrefs.SetFloat("VelocidadFlechas", speedMultiplier);
        PlayerPrefs.Save();
    }

    public void SetTecla(string direccion, KeyCode nuevaTecla)
    {
        switch (direccion)
        {
            case "Izq":
                teclaIzq = nuevaTecla;
                PlayerPrefs.SetInt("TeclaIzq", (int)nuevaTecla);
                break;
            case "Up":
                teclaUp = nuevaTecla;
                PlayerPrefs.SetInt("TeclaUp", (int)nuevaTecla);
                break;
            case "Down":
                teclaDown = nuevaTecla;
                PlayerPrefs.SetInt("TeclaDown", (int)nuevaTecla);
                break;
            case "Der":
                teclaDer = nuevaTecla;
                PlayerPrefs.SetInt("TeclaDer", (int)nuevaTecla);
                break;
        }
        PlayerPrefs.Save();
    }

    // Aplica un preset de 4 carriles de izquierda a derecha:
    // (1º Izquierda, 2º Arriba, 3º Abajo, 4º Derecha)
    public void AplicarPreset(string preset)
    {
        switch (preset)
        {
            case "QWER":
                SetTeclasDirecto(KeyCode.Q, KeyCode.W, KeyCode.E, KeyCode.R);
                break;
            case "WASD":
                // 1º Izq: A | 2º Arriba: W | 3º Abajo: S | 4º Der: D
                SetTeclasDirecto(KeyCode.A, KeyCode.W, KeyCode.S, KeyCode.D);
                break;
            case "ASDF":
                // 1º Izq: A | 2º Arriba: S | 3º Abajo: D | 4º Der: F
                SetTeclasDirecto(KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F);
                break;
            case "Flechas":
                // 1º Izq: LeftArrow | 2º Arriba: UpArrow | 3º Abajo: DownArrow | 4º Der: RightArrow
                SetTeclasDirecto(KeyCode.LeftArrow, KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.RightArrow);
                break;
            case "DFJK":
            default:
                // 1º Izq: D | 2º Arriba: F | 3º Abajo: J | 4º Der: K
                SetTeclasDirecto(KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K);
                break;
        }
    }

    // Parámetros en orden visual de izquierda a derecha: (Izq, Arriba, Abajo, Der)
    private void SetTeclasDirecto(KeyCode izq, KeyCode up, KeyCode down, KeyCode der)
    {
        teclaIzq = izq;
        teclaUp = up;
        teclaDown = down;
        teclaDer = der;

        PlayerPrefs.SetInt("TeclaIzq", (int)izq);
        PlayerPrefs.SetInt("TeclaUp", (int)up);
        PlayerPrefs.SetInt("TeclaDown", (int)down);
        PlayerPrefs.SetInt("TeclaDer", (int)der);
        PlayerPrefs.Save();
    }

    public void RestablecerTeclas()
    {
        AplicarPreset("DFJK");
    }

    // Devuelve los 4 carriles estrictamente de izquierda a derecha
    public KeyCode[] ObtenerTeclasCarriles()
    {
        return new KeyCode[] { teclaIzq, teclaUp, teclaDown, teclaDer };
    }

    public static string FormatearEtiquetaTecla(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.LeftArrow: return "<";
            case KeyCode.DownArrow: return "v";
            case KeyCode.UpArrow: return "^";
            case KeyCode.RightArrow: return ">";
            default: return key.ToString().ToUpper();
        }
    }

    public void ResetScore() => score = 0;

    public void AddScore(int value) => score = Mathf.Max(0, score + value);
}