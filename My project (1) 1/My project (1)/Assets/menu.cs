using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
    public GameObject panelPausa;
    public GameObject botonPausa;
    public GameObject botonMenu;
    public GameObject botonReinicio;
    //-----------------------------------------
    public GameObject panelGameOver;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IrJuego()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Pausar()
    {
        panelPausa.SetActive(true);// activa y oprendemos gameobjects
        botonPausa.SetActive(false);
        Time.timeScale = 0f; // se detiene pero sigue funcionando las funciones

    }

    public void DesPausar()
    {
        panelPausa.SetActive(false);
        botonPausa.SetActive(true);
        Time.timeScale = 1f; 
    }

    public void P_Menu()
    {
        SceneManager.LoadScene("Pantalla_Inicio");
    }

    public void Reinicio()
    {
        SceneManager.LoadScene("SampleScene");
    }

    //----------------------------------------------

    public Vida VidaScript;
    public void GameOver() 
    {
        
        if (VidaScript.vidas <= 0) {
            panelGameOver.SetActive(true);
            Time.timeScale = 1f;
        }
    }
}
