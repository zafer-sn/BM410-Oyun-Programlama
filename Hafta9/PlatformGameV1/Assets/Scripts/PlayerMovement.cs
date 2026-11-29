using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D playerRB2D;
    float moveX;
    public float moveSpeed;
    private void Start()
    {
        playerRB2D = gameObject.GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        moveX = Input.GetAxis("Horizontal");
    }
    private void FixedUpdate()
    {
        playerRB2D.linearVelocity = new Vector2(moveX * moveSpeed, playerRB2D.linearVelocity.y);
    }
}
