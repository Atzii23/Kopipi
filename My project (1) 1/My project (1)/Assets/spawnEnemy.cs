using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
public class spawnEnemy : MonoBehaviour
{
    NavMeshAgent agente;
    GameObject jugador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        jugador = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        agente.SetDestination(jugador.transform.position);
    }
}
