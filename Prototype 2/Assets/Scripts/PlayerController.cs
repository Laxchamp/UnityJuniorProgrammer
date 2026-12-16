using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction moveAction;
    public Vector2 moveInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed = 10.0f;




    void Start()
    {
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * speed);

        if (transform.position.x < -10){
            transform.position = new Vector3(-10, transform.position.y, transform.position.z)
        }
    }
}
