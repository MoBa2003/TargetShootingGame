using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class FPSMovment : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   public CharacterController controller;
   public float walkSpeed = 10f;
   public float gravity = -9.81f;
   public float jumpHeight = 3f;
   
   public Transform groundCheck;
   public float groundDistance = 0.4f;
   public LayerMask groundMask;
   
   Vector3  velocity;
   
   public bool isGrounded;
   
    // Update is called once per frame
    void Update()
    {
       isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

       if (isGrounded && velocity.y < 0)
       {
           velocity.y = -2f;
       }

       if (Input.GetButton("Jump") && isGrounded)
       {
           velocity.y = math.sqrt(jumpHeight * -2f * gravity);
       }
       
       float x = Input.GetAxis("Horizontal");
       float z = Input.GetAxis("Vertical");
       Vector3 move = transform.right*x + transform.forward*z;
       controller.Move(move*walkSpeed*Time.deltaTime);

       velocity.y += gravity * Time.deltaTime;
       controller.Move(velocity * Time.deltaTime);
    }
}
