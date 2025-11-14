using UnityEngine;

public class PaddleController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 10f;

    private Rigidbody2D rb;
    private float moveInput;

    private bool touchingLeftWall = false;
    private bool touchingRightWall = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        Vector2 velocity = new Vector2(moveInput * speed, 0f);

        // Prevent movement into walls
        if ((touchingLeftWall && moveInput < 0f) || (touchingRightWall && moveInput > 0f))
        {
            velocity = Vector2.zero;
        }

        rb.linearVelocity = velocity;
    }

    // Detect when paddle starts colliding with wall
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            if (collision.transform.position.x < transform.position.x)
                touchingLeftWall = true;
            else
                touchingRightWall = true;
        }
    }

    // Detect when paddle stops colliding with wall
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            if (collision.transform.position.x < transform.position.x)
                touchingLeftWall = false;
            else
                touchingRightWall = false;
        }
    }
}
