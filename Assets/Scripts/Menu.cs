using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngineInternal;
public class Menu : MonoBehaviour
{
    public void jugar()
    {
        SceneManager.LoadScene(8);
    }

    public void Nvl1()
    {
        SceneManager.LoadScene(1);
    }

    public void Nvl2()
    {
        SceneManager.LoadScene(3);
    }

    public void Nvl3()
    {
        SceneManager.LoadScene(5);
    }

    public void Historia3()
    {
        SceneManager.LoadScene(9);
    }

    public void Volverajugar() 
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetScore();
        }
        SceneManager.LoadScene(8);
    }


    public void Salir()
    {
        Application.Quit();
    }
    public void VolverAlMenu() 
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetScore();
        }
        SceneManager.LoadScene(0);
    }
}
