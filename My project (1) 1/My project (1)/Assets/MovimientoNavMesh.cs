using UnityEngine;
using UnityEngine.AI;

public class MovimientoNavMesh : MonoBehaviour
{

    public GameObject target;//hacia donde se va a dirigir el jugador
    public GameObject targetBase;//donde va a esperar el jugador el enemigo, no se va a mover hasta que el jugador no se acerque
    NavMeshAgent agente;//hace referencia al componente navmesh del enemigo, componente q hace que se mueva dentro del escenario

    public float distanciaMinima;// es la distancia minima en la que el jugador debe moverse

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agente = GetComponent<NavMeshAgent>();// el agente agarra el componente navmesh, lo busca y lo agarrra
        target = GameObject.FindGameObjectWithTag("Player");// el tarjet es un objeto y va a ir a buscarlo, el player, el tarjet llena la variable tarjet con el player
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, target.transform.position) < distanciaMinima)//calcula la distancia entte los dos puntos
            //entre la posicion y la posicion del tarjet, el numero lo compara y si es menor hace esto
        {
            agente.SetDestination(target.transform.position);
        }
        else// si es mayor hace esto 
        {
            agente.SetDestination(targetBase.transform.position);
        }
    }
}
