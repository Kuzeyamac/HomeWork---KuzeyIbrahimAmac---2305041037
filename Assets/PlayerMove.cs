using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f; 
    private CharacterController controller;

    void Start()
    {
        
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        
        transform.Rotate(0, turnInput * 100 * Time.deltaTime, 0);

        
        Vector3 move = transform.forward * moveInput * speed;
        controller.SimpleMove(move);
    }
}