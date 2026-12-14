using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    //Movement tuning
    public float speed = 10.0f;
    public float turnSpeed=10.0f;

    // Input System action exposed in Inspector for binding (WASD/Arrowkeys)
    public InputAction moveAction;

    // Current input value (x = left/right, y = forward/back), kept private for internal use
    public Vector2 moveInput;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read the 2D vector from the MoveAction (x: horizotal, y:vertical)
        moveInput = moveAction.ReadValue<Vector2>();

        // Move the vehicle forward/backward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);

        //Move the vehicle left/right
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * moveInput.x);
        


    }

}
