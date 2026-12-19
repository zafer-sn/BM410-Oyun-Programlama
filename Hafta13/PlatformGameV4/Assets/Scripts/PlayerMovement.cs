using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    bool isFacingRight = true;
    Animator playerAnimator;
    Rigidbody2D playerRB2D;
    float moveX;
    public float moveSpeed;
    // Jump
    float moveY;
    public float jumpSpeed;
    public bool isGrounded;
    public Transform foot;
    public float groundRadius;
    public LayerMask groundMask;
    public float jumpFreq;
    public float nextJumpTime;

    private void Start()
    {
        playerRB2D = gameObject.GetComponent<Rigidbody2D>();
        playerAnimator = gameObject.GetComponent<Animator>();
    }
    private void Update()
    {
        moveX = Input.GetAxis("Horizontal");
        moveY = Input.GetAxis("Vertical");
        playerAnimator.SetFloat("playerSpeed", Mathf.Abs(moveX));
        if(moveX < 0 && isFacingRight)
        {
            FlipFace();
        } else if (moveX > 0 && !isFacingRight)
        {
            FlipFace();
        }

    }
    private void FixedUpdate()
    {
        IsGrounded();
        if(moveY > 0 && isGrounded && (nextJumpTime < Time.timeSinceLevelLoad))
        {
            playerRB2D.AddForce(new Vector2(0f, jumpSpeed));
            nextJumpTime = Time.timeSinceLevelLoad + jumpFreq;
        }
        playerRB2D.linearVelocity = new Vector2(moveX * moveSpeed, playerRB2D.linearVelocity.y);
    }
    void FlipFace()
    {
        isFacingRight = !isFacingRight;
        //gameObject.transform.localScale.x *= -1;
        //gameObject.GetComponent<Rigi>
        Vector3 tempScale = gameObject.transform.localScale;
        tempScale.x *= -1;
        gameObject.transform.localScale = tempScale;
    }
    void IsGrounded()
    {
        isGrounded = Physics2D.OverlapCircle
            (
                foot.position,
                groundRadius,
                groundMask
            );
        playerAnimator.SetBool("isGrounded", isGrounded);
    }
}
