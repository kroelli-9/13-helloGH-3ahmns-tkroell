using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]

public class RigidBodyPlayerController : MonoBehaviour
{

    private Rigidbody playerRb;

    private Transform cam;

    [Header("Player Settings")]
    [SerializeField]
    private float speed = 0.8f;    //How fast the player can move
    [SerializeField]
    private float runSpeed = 2;    //How fast the player can run
    [SerializeField]
    private float turnSpeed = 5;    //How fast the player can turn
    [SerializeField]
    private float jumpPower = 5;

    //For DoubleJump
    [SerializeField]
    private bool doubleJump;
    private int jumpCount;
    //

    [Header("Floor Settings")]
    [SerializeField]
    private Transform feet;
    [SerializeField]
    private LayerMask floorLayer;
    [SerializeField]
    private float checkRadius = 0.1f;

    private GameManager gameManager;


    /*What does SerializeField mean? It means you can edit these variables in the editor!*/

    Vector3 directionPos;   //The direction the player is facing
    Vector3 storDir;

    private float horizontal;
    private float vertical;
    private bool jumpInput;
    private bool runInput;
    private bool onGround;
    private string currenPlayerName;

    //New Input System
    private InputAction move;
    private InputAction jump;
    private InputAction run;


    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    void Start()
    {
        //Initialize references
        playerRb = GetComponent<Rigidbody>();
        cam = Camera.main.transform;
        onGround = true;    //The player starts out on the ground
        currenPlayerName = gameObject.name;
        move = InputSystem.actions.FindAction("Move");
        jump = InputSystem.actions.FindAction("Jump");
        run = InputSystem.actions.FindAction("Sprint");
    }

    private void Update()
    {
        //Inputs
        horizontal = move.ReadValue<Vector2>().x;
        vertical = move.ReadValue<Vector2>().y;
        jumpInput = jump.triggered;
        runInput = run.IsPressed();

        if (Physics.CheckSphere(feet.transform.position, checkRadius, floorLayer))
        {
            onGround = true;
            playerRb.linearDamping = 5f;
            jumpCount = 0;

        }
        else
        {
            playerRb.linearDamping = 0f;
            onGround = false;
        }

        //Jump controls

        if (doubleJump)
        {
            if (jumpInput)
            {
                jumpCount++;
                if (jumpCount <= 1)
                {
                    playerRb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);

                }
            }
        }
        else if (!doubleJump)
        {
            if (jumpInput && onGround)
            {
                playerRb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            }
        }

    }


    void FixedUpdate()
    {
        
        // Remove vertical component from camera directions
        Vector3 camForward = cam.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = cam.right;
        camRight.y = 0;
        camRight.Normalize();

        storDir = camRight; // Adjusted to use normalized horizontal direction

        float currentSpeed = speed;

        if (runInput)
        {
            currentSpeed = runSpeed;
        }

        if (onGround)
        {
            // Use adjusted camera directions for movement
            playerRb.AddForce(((camRight * horizontal) + (camForward * vertical)) * currentSpeed / Time.deltaTime);
        }
        

        /*Rotates the Character*/
        //Find a position in front of where the camera is looking
        directionPos = transform.position + (storDir * horizontal) + (cam.forward * vertical);
        //Find the direction from that position
        Vector3 dir = directionPos - transform.position;
        dir.y = 0;  //The player should not be bouncing up and down.

        //If the player has been given input, we move!
        if (horizontal != 0 || vertical != 0)
        {
            //find the angle, between the character's rotation and where the camera is looking
            float angle = Quaternion.Angle(transform.rotation, Quaternion.LookRotation(dir));

            //and if it's not zero (to avoid a warning)
            if (angle != 0)   //look towards the camera
            { playerRb.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime); }
        }
    }

    void OnCollisionEnter(Collision other)
    {
        gameManager.EnteredCollision(other.gameObject.tag, currenPlayerName, other.gameObject);
    }

    void OnCollisionExit(Collision other)
    {
        gameManager.ExitCollision(other.gameObject.tag, currenPlayerName, other.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        gameManager.EnteredCollision(other.gameObject.tag, currenPlayerName, other.gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        gameManager.ExitCollision(other.gameObject.tag, currenPlayerName, other.gameObject);
    }
}

