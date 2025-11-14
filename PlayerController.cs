using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Keyboard keyboard;
    private Vector3 movementDirection = Vector3.zero;
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool facingRight = true;

    void Start()
    {
        keyboard = Keyboard.current;
        rb = GetComponent<Rigidbody2D>();

        
    }

    void Update()
    {
        HandleInput();
        MovePlayer();
        CheckGround();
        FlipSprite();
    }

    void HandleInput()
    {
        movementDirection = Vector3.zero;

        if (keyboard != null)
        {
           
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
                movementDirection += Vector3.left;

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
                movementDirection += Vector3.right;

            
            if (movementDirection != Vector3.zero)
                movementDirection.Normalize();

            
            if ((keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame) && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }
    }

    void MovePlayer()
    {
        
        Vector3 newPosition = transform.position + movementDirection * speed * Time.deltaTime;

        
        if (newPosition.x < -10f || newPosition.x > 10f)
        {
           
            newPosition.x = transform.position.x;
        }

        transform.position = newPosition;
    }

    void CheckGround()
    {
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void FlipSprite()
    {
        if (movementDirection.x > 0 && !facingRight)
        {
            facingRight = true;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else if (movementDirection.x < 0 && facingRight)
        {
            facingRight = false;
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
