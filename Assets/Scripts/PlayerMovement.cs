using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rbPlayer;

    public float moveSpeed = 5.0f;

    public float jumpPower = 10.0f;

    private bool canJump;

    private float horizontalMove;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        rbPlayer.linearVelocity = new Vector2(horizontalMove * moveSpeed, rbPlayer.linearVelocityY);

        if (rbPlayer.linearVelocityY > 0 && (Physics2D.GetIgnoreLayerCollision(6, 8) == false))
        {
            Physics2D.IgnoreLayerCollision(6, 8, true);
            // Debug.Log(Physics2D.GetIgnoreLayerCollision(6, 8));
        }
        else if (rbPlayer.linearVelocityY <= 0 && (Physics2D.GetIgnoreLayerCollision(6, 8) == true))
        {
            Physics2D.IgnoreLayerCollision(6, 8, false);
            // Debug.Log(Physics2D.GetIgnoreLayerCollision(6, 8));
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMove = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (canJump == true)
        {
            if (context.performed)
            {
                rbPlayer.linearVelocity = new Vector2(rbPlayer.linearVelocityX, jumpPower);
            }
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "Floor")
        {
            canJump = true;
        }

        if (other.gameObject.layer == 8)
        {
            canJump = true;
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            canJump = false;
        }
    }
}
