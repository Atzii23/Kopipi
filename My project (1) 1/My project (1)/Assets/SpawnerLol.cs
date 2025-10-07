using UnityEngine;

public class SpawnerLol : MonoBehaviour
{
    public GameObject enemigoPrefab;
    public float tiempo;
    float contador;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LanzarEnemigo();
    }

    // Update is called once per frame
    void Update()
    {
        contador = contador + Time.deltaTime;
        if (contador > tiempo)
        { 
            LanzarEnemigo();
            contador = 0;
        }

    }

    void LanzarEnemigo()
    {
        Instantiate(enemigoPrefab, transform.position, transform.rotation);
    }
}

