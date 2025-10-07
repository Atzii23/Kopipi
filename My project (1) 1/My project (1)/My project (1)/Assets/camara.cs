using UnityEngine;

public class camara : MonoBehaviour
{
    public GameObject Player;
    public Vector3 offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
     transform.position = Player.transform.position + offset;   
    }
}
