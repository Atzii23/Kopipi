
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float contador;
  
    private GameObject manager;

    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("conta");
    }

    // Update is called once per frame
    void Update()
    {
        if (contador <= 0) {
            manager.GetComponent<stats>().sumarPuntos();
            Destroy(this.gameObject);
        }

        
    }

    // Método que recibe daño
   
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("bala"))
        {
            contador--;
            Destroy(other.gameObject);
        }

    }
    
    

    
}
