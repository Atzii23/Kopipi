using UnityEngine;
using TMPro;

public class Vida : MonoBehaviour
{
    public int vidas;
    public TMP_Text texto;
    //-------------------------------------------
    public menu gameMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        texto.text = vidas.ToString();

        //---------------------------------------
        if (vidas <= 0)
        {
            gameMenu.GameOver(); // llama al gameover cuando muera
        }
    }

    void OnTriggerEnter(Collider other)//cuando detecta un objeto y detecta si tiene un tag-objeto le suma un numero y 
                                       //hace que cuando colicione lo va a contar y luego lo va a destruir
    {
        if (other.gameObject.CompareTag("enemigo"))
        {
            vidas = vidas - 1;
            //contador++;
            Destroy(other.gameObject);
        }
    }
}
