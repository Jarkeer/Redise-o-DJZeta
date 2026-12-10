using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;

    // Multiplicador de velocidad
    public float speedMultiplier = 1.0f;

    // Teclas configurables (por defecto A, S, W, D)
    public KeyCode teclaIzq = KeyCode.A;
    public KeyCode teclaDown = KeyCode.S;
    public KeyCode teclaUp = KeyCode.W;
    public KeyCode teclaDer = KeyCode.D;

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
        teclaIzq = (KeyCode)PlayerPrefs.GetInt("TeclaIzq", (int)KeyCode.A);
        teclaDown = (KeyCode)PlayerPrefs.GetInt("TeclaDown", (int)KeyCode.S);
        teclaUp = (KeyCode)PlayerPrefs.GetInt("TeclaUp", (int)KeyCode.W);
        teclaDer = (KeyCode)PlayerPrefs.GetInt("TeclaDer", (int)KeyCode.D);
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
            case "Down":
                teclaDown = nuevaTecla;
                PlayerPrefs.SetInt("TeclaDown", (int)nuevaTecla);
                break;
            case "Up":
                teclaUp = nuevaTecla;
                PlayerPrefs.SetInt("TeclaUp", (int)nuevaTecla);
                break;
            case "Der":
                teclaDer = nuevaTecla;
                PlayerPrefs.SetInt("TeclaDer", (int)nuevaTecla);
                break;
        }
        PlayerPrefs.Save();
    }

    public void RestablecerTeclas()
    {
        SetTecla("Izq", KeyCode.A);
        SetTecla("Down", KeyCode.S);
        SetTecla("Up", KeyCode.W);
        SetTecla("Der", KeyCode.D);
    }

    public void ResetScore() => score = 0;

    public void AddScore(int value) => score = Mathf.Max(0, score + value);
}