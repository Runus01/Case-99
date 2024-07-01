using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Animator animator;
    public float moveSpeed = 5f; // Adjusted for smoother movement
    private Rigidbody2D rb;
    private Vector2[] directions = new Vector2[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("isRunning", false);

        // Start initial movement direction as right (90 degrees)
        Vector2 initialDirection = Vector2.right;
        rb.velocity = initialDirection * moveSpeed;
        animator.SetBool("isRunning", true);
    }

    void FixedUpdate()
    {
        // Ensure the velocity remains constant
        rb.velocity = rb.velocity.normalized * moveSpeed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check collision with maze walls or boundaries
        if (collision.gameObject.CompareTag("MazeWall"))
        {
            ChangeDirection();
        }
    }

    void ChangeDirection()
    {
        animator.SetBool("isRunning", false);

        // Get the current direction and choose a new direction
        Vector2 currentDirection = rb.velocity.normalized;
        Vector2 newDirection;

        do
        {
            newDirection = directions[Random.Range(0, directions.Length)];
        } while (newDirection == currentDirection || newDirection == -currentDirection);

        // Set the new direction with constant speed
        rb.velocity = newDirection * moveSpeed;

        animator.SetBool("isRunning", true);
    }
}
/*public class EnemyMovement : MonoBehaviour
{
    private Animator animator;
    public float moveSpeed = 10f;
    private Rigidbody2D rb;
    private Vector2[] directions = new Vector2[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("isRunning", false);

        // Start initial movement direction as right (90 degrees)
        Vector2 initialDirection = Vector2.right;
        rb.velocity = initialDirection * moveSpeed;
        animator.SetBool("isRunning", true);
    }

    void FixedUpdate()
    {
        // Check if the velocity is zero (when hitting a wall or boundary)
        if (rb.velocity.magnitude < 0.1f)
        {
            ChangeDirection();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check collision with maze walls or boundaries
        if (collision.gameObject.CompareTag("MazeWall"))
        {
            ChangeDirection();
        }
    }

    void ChangeDirection()
    {
        animator.SetBool("isRunning", false);

        // Get the current direction and choose a new direction
        Vector2 currentDirection = rb.velocity.normalized;
        Vector2 newDirection;

        do
        {
            newDirection = directions[Random.Range(0, directions.Length)];
        } while (newDirection == currentDirection);

        rb.velocity = newDirection * moveSpeed;
        animator.SetBool("isRunning", true);
    }
}*/
/*public class EnemyMovement : MonoBehaviour
{   
    private Animator animator;
    public float moveSpeed = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("isRunning", false);

        // Start initial movement direction as right (90 degrees)
        Vector2 initialDirection = Vector2.right;
        rb.velocity = initialDirection * moveSpeed;
        animator.SetBool("isRunning", true);
    }

    void FixedUpdate()
    {
        // Check if the velocity is zero (when hitting a wall or boundary)
        if (rb.velocity.magnitude < 0.1f)
        {
            ChangeDirection();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check collision with maze walls or boundaries
        if (collision.gameObject.CompareTag("MazeWall"))
        {
            ChangeDirection();
        }
    }

    void ChangeDirection()
    {
        animator.SetBool("isRunning", false);
        
        // Choose a new direction randomly from up, down, left, or right
        Vector2[] directions = new Vector2[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        Vector2 newDirection = directions[Random.Range(0, directions.Length)];
        
        rb.velocity = newDirection * moveSpeed;

        animator.SetBool("isRunning", true);
    }
}*/
/*public class EnemyMovement : MonoBehaviour
{   
    private Animator animator;
    public float moveSpeed = 10f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetBool("isRunning", false);

        // Start initial movement direction randomly
        Vector2 initialDirection = Random.insideUnitCircle.normalized;
        rb.velocity = initialDirection * moveSpeed;
        animator.SetBool("isRunning", true);
    }

    void FixedUpdate()
    {
        // Check if the velocity is zero (when hitting a wall or boundary)
        if (rb.velocity.magnitude < 0.1f)
        {
            // Change direction randomly
            animator.SetBool("isRunning", false);
            Vector2 movement = rb.velocity.normalized * moveSpeed * Time.deltaTime;
            rb.MovePosition(rb.position + movement);
            animator.SetBool("isRunning", true);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check collision with maze walls or boundaries
        if (collision.gameObject.CompareTag("MazeWall"))
        {
            // Change direction randomly on collision
            animator.SetBool("isRunning", false);
            // Rotate 90 degrees clockwise
            rb.MoveRotation(rb.rotation + 90f);
            Vector2 movement = rb.velocity.normalized * moveSpeed * Time.deltaTime;
            rb.MovePosition(rb.position + movement);
            animator.SetBool("isRunning", true);
        }
    }
}*/
