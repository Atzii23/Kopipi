using UnityEngine;


public class Disparar : MonoBehaviour
{
    public GameObject proyectil; // aqui se almacena el lproyecto
    public Transform puntoDisparo;// de ese punto va a salir el proyectil, es el punto exacto de donde saldra la bala
    public float fuerzaDisparo;// se puede manipular dependiendo de la fuerza que se le de



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void DispararProyectil()
    {
        GameObject nuevoProyectil = Instantiate(proyectil, puntoDisparo.position, puntoDisparo.rotation);
        //cuando dispare va a generar un nuevo game object llamado nuevo proyectil,instantie llama al objeto, va a aparecer objertos de la escena, en donde 
        //hacia donde va a andar volteando
        Rigidbody rbProyectil = nuevoProyectil.GetComponent<Rigidbody>(); 
        //le pide el rigidbody, agarra el rb de la bala
        rbProyectil.AddForce(puntoDisparo.forward * fuerzaDisparo, ForceMode.Impulse);
        //le agrega una fuerza, hacia enfrente y lo multiplica con la fuerza
    }
}
