using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Player_Controller : MonoBehaviour
{
    [SerializeField] private float speed;
    // Reference to the Input Action for movement
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference whistle;
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap collisionTilemap;
    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private Player_Interaction interaction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get the Rigidbody2D component attached to the player GameObject
        rb = GetComponent<Rigidbody2D>();
        interaction = GetComponent<Player_Interaction>();
    }

    // Update is called once per frame
    void Update()
    {
        MovementInput();
    }

    void FixedUpdate()
    {
        Movement();
    }

    private bool CanMove(Vector2 moveDirection)
    {
        Vector3Int gridPositon = groundTilemap.WorldToCell(transform.position + (Vector3)moveDirection);
        if (!groundTilemap.HasTile(gridPositon) || collisionTilemap.HasTile(gridPositon))
        {
            return false;
        }

        else
        {
            return true;
        }
    }

    //Making the player move
    private void Movement()
    {
        if (CanMove(moveDirection))
        {
            // Set the linear velocity of the Rigidbody2D based on the moveDirection and speed
            rb.linearVelocity = new Vector2(moveDirection.x * speed, moveDirection.y * speed);
        }

    }

    //Reading the movement input from the Input Action
    private void MovementInput()
    {
        // Read the movement input from the Input Action and store it in moveDirection
        moveDirection = move.action.ReadValue<Vector2>();

        // If the player is moving, update the facing direction in the interaction script
        if (moveDirection != Vector2.zero)
        {
            interaction.SetFacingDirection(moveDirection);
        }
    }

    void OnEnable()
    {
        // Enable the movement and whistle Input Actions when the script is enabled
        whistle.action.started += WhistleStarted;
    }

    void OnDisable()
    {
        whistle.action.started -= WhistleStarted;
    }

    private void WhistleStarted(InputAction.CallbackContext context)
    {
        // Try to push the object in front
        interaction.TryPush();
        Debug.Log("Whistle button pressed");
    }

}
