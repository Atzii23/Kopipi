using UnityEngine;
using UnityEngine.InputSystem;

public class Move : MonoBehaviour
{
    public InputActionAsset InputActions;  //hace referencia al input

    InputAction playerMove; //movimiento del personaje
    InputAction playerJump; //salto del personaje
    InputAction playerAttack;

    Vector2 moveInput; //variable de 2 vectores, valor q tiene dos valores (x, y) 0.0 

    public Rigidbody rb; //componente que nos permite tener gravedad identifica donde esta el rigidbody

    public float speed; //velocidad, para q se mueva mas rapido
    public float jumpForce; //fuerza de salto, q tan alto va a brincar

    public Disparar DispararScript; //se llama a otra clase, se tiene que arrastrar para que lo identifique
    private void OnEnable()
    {
        InputActions.Enable(); 
    }

    private void OnDisable()
    {
        InputActions.Disable(); 
    }

    //identifica cuando se desactiva o se activa
    void Awake()
    {
        playerMove = InputSystem.actions.FindAction("Move"); 
        playerJump = InputSystem.actions.FindAction("Jump");
        playerAttack = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        moveInput = playerMove.ReadValue<Vector2>();

        //.WasPressedThisFrame = se ejecuta una vez al presionar la tecla/boton
        //.IsPressed = se ejecuta mientras esta presiondad en todos los frames
        //.WasRelaeasedThisFrame = se ejecuta 1 vez al soltar la tecla/boton
        if (playerJump.WasPressedThisFrame()) 
        {
            Jump();
        }

        if (playerAttack.WasPressedThisFrame()) 
        {
            DispararScript.DispararProyectil();
                Debug.Log("attake papu");
        }


        rb.MovePosition(rb.position + new Vector3(moveInput.x, 0, moveInput.y) * speed * Time.deltaTime); 
        //da moviemiento

        if(moveInput != Vector2.zero)//para q el personaje rote a donde se estse moviendo, gira al personaje en donde se este moviendo
        {
            transform.forward = new Vector3(moveInput.x, 0, moveInput.y); 
        }
    }
    
    void Jump()//hace q al rigid le de fuerza y luego se multiplique por el valor
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); 
        
    }
}
