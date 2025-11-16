using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public int speed = 5;
    public int jumpForce = 450;
    bool isGrounded = true;
    Rigidbody2D rb;
    float horizontal_input;
    float jump_input;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontal_input = Input.GetAxis("Horizontal");
        jump_input = Input.GetAxis("Jump");
    }

    void FixedUpdate() {
        rb.linearVelocityX = speed * horizontal_input;

        if(jump_input > 0 && isGrounded) {
            rb.AddForceY(jumpForce);
            isGrounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.tag == "Ground")
        {    
            isGrounded = true;
        }
        if (collision.gameObject.tag == "Water")
        {
            Destroy(gameObject);
        }
    }
}
