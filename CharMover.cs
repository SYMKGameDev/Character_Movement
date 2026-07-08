using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class CharMover : MonoBehaviour
{
    [Header("References")]

    public Rigidbody2D rb;
    public LayerMask groundGrapplable;
    public Renderer rend;

    [Header("Movement Values")]
    public float walkSpeed;
    
    public float acceleration;              //Acceleration rate
    public float decceleration;             //Decceleration rate
    public float accPower;                  //Power used to calculate the acceleration strength
    public float friction;                  //Friction power

    [Header("Jump Values")]
    public float jumpPower;
    
    [Header("Collisions")]
    public float collisionRadius;
    private Vector2 bottomPoint;
    private Vector2 rightPoint;
    private Vector2 leftPoint;

    [Header("States")]
    public bool isFacingRight;
    private float horizontalMoveDirection;
    public bool isGrounded;
    public bool isOnWall;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<Renderer>();
        isFacingRight = true;
    }

    // Update is called once per frame
    void Update()
    {
        CollisionValues();
        
        isGrounded = Grounded();
        isOnWall = OnWall();

        //Flipping character to be in the same direction as the movement
        if (!isFacingRight && horizontalMoveDirection > 0f)
        {
            Flip();
        }
        else if (isFacingRight && horizontalMoveDirection < 0f)
        {
            Flip();
        }
    }

    void FixedUpdate()
    {
        Movement();
    }


    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector2 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMoveDirection = context.ReadValue<Vector2>().x;
    }

    public void Movement()
    {
        float targetSpeed = horizontalMoveDirection * walkSpeed;            //Target speed
        float speedDif = targetSpeed - rb.linearVelocity.x;                 //Difference between the target and the player speeds
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01) ? acceleration : decceleration;   //Accelerates if movement is inputted, deccelerates otherwise
        float movement = Mathf.Pow(Mathf.Abs(speedDif) * accelRate, accPower) * Mathf.Sign(speedDif); //Changes the speed of the acceleration, larger if smaller speed

        rb.AddForce(movement*Vector2.right);                                //Adds a force to move player

        if (isGrounded && horizontalMoveDirection == 0)
        {
            float fricAmount = Mathf.Min(Mathf.Abs(rb.linearVelocity.x), Mathf.Abs(friction));
            fricAmount *= Mathf.Sign(rb.linearVelocity.x);
            rb.AddForce(Vector2.right* -fricAmount, ForceMode2D.Impulse);                               //Prevents slipping by adding a small friction force when input is canceled
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }

        if (context.canceled && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);           //Jump cut
        }
    }

    public void CollisionValues()
    {
        bottomPoint = new Vector2 (rend.bounds.center.x, rend.bounds.min.y);
        rightPoint = new Vector2 (rend.bounds.max.x, rend.bounds.center.y);
        leftPoint = new Vector2 (rend.bounds.min.x, rend.bounds.center.y);
    }

    private bool Grounded()
    {
        return Physics2D.OverlapCircle(bottomPoint, collisionRadius, groundGrapplable);
    }

    private bool OnWall()
    {
        return Physics2D.OverlapCircle(rightPoint, collisionRadius, groundGrapplable) 
                || Physics2D.OverlapCircle(leftPoint, collisionRadius, groundGrapplable);
    }
}
