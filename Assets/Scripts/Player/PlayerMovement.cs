using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private float horForce = 10f;
    [SerializeField] private float vertForce = 10f;
    [SerializeField] private float max_horForce = 50f;
    [SerializeField] private float max_vertForce = 20f;
    [SerializeField] private float wallJumpForceX = 10f;
    [SerializeField] private float wallJumpForceY = 10f;
    [SerializeField] private int max_jumps = 2;
    [SerializeField] private float dashForce = 20f;
    [SerializeField] private float dashCooldown = 1f;

    private int jumpsRemaining;

    private bool rightarrow = false;
    private bool leftarrow = false;
    private bool spacepressed = false;
    private bool shouldJump = false;
    private bool isGrounded = false;
    private bool isTouchingWall = false;
    private bool dashPressed = false;
    private bool canDash = true;
    private Vector2 dashDirection;
    private bool isDashing = false;
    private int wallDirection = 0;
    private Vector2 groundTarget = Vector2.zero;
    private float zAngle = 0f;
    private float previousVerticalVelocity;
    private bool wasGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(dashDirection * dashForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.15f);

        canDash = false;
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpsRemaining = max_jumps;
    }

    // Update is called once per frame
    void Update()
    {
        rightarrow = Input.GetKey(KeyCode.D);
        leftarrow = Input.GetKey(KeyCode.A);
        spacepressed = Input.GetKeyDown(KeyCode.Space);
        dashPressed = Input.GetKeyDown(KeyCode.LeftShift);



        if (dashPressed && canDash)
        {
            dashDirection = Vector2.zero;

            if (rightarrow)
                dashDirection += Vector2.right;

            if (leftarrow)
                dashDirection += Vector2.left;

            if (Input.GetKey(KeyCode.W))
                dashDirection += Vector2.up;

            if (Input.GetKey(KeyCode.S))
                dashDirection += Vector2.down;

            // If no direction pressed, dash forward based on velocity
            if (dashDirection == Vector2.zero)
            {
                if (rb.linearVelocity.x >= 0)
                    dashDirection = Vector2.right;
                else
                    dashDirection = Vector2.left;
            }

            dashDirection.Normalize();

            StartCoroutine(Dash());
        }

        if (spacepressed && !shouldJump)
        {
            // Normal jump
            if (jumpsRemaining > 0)
            {
                shouldJump = true;
                jumpsRemaining--;
            }
            // Wall jump
            else if (isTouchingWall && !isGrounded)
            {
                shouldJump = true;
            }
        }
        var tangetAngle = Vector2.SignedAngle(Vector2.left, groundTarget);
        //zAngle = Mathf.Lerp(zAngle, tangetAngle, Time.deltaTime * 10f);
        //transform.rotation = Quaternion.Euler(new Vector3(0, 0, zAngle));
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 0, tangetAngle)), Time.deltaTime * 10);
    }
    void FixedUpdate()
    {

        previousVerticalVelocity = rb.linearVelocity.y;
        Vector2 rayCastDir = isGrounded ? Vector2.Perpendicular(groundTarget) : Vector2.down;

        RaycastHit2D hitsRes = Physics2D.Raycast(transform.position, rayCastDir, 1f, LayerMask.GetMask("Ground"));
        isGrounded = hitsRes.collider != null;

        if (isGrounded)
        {
            jumpsRemaining = max_jumps;
        }

        if (isGrounded)
        {
            canDash = true;
        }
        groundTarget = isGrounded ? Vector2.Perpendicular(hitsRes.normal) : Vector2.zero;
        if (rightarrow) rb.AddForce(Vector2.right * horForce);
        if (leftarrow) rb.AddForce(Vector2.left * horForce);


        if (shouldJump)
        {
            shouldJump = false;

            if (isTouchingWall && !isGrounded)
            {
                rb.linearVelocity = Vector2.zero;

                Vector2 jumpDir = new Vector2(
                    -wallDirection * wallJumpForceX,
                    wallJumpForceY
                );

                rb.AddForce(jumpDir, ForceMode2D.Impulse);
            }
            else
            {
                rb.AddForce(Vector2.up * vertForce, ForceMode2D.Impulse);
            }
        }

        float horizontalSpeed = Mathf.Clamp(rb.linearVelocityX, -max_horForce, max_horForce);
        float verticalSpeed = Mathf.Clamp(rb.linearVelocityY, -max_vertForce, max_vertForce);
        rb.linearVelocity = new Vector2(horizontalSpeed, verticalSpeed);

        Vector2 velocity = rb.linearVelocity;
        float maxspeed = new Vector2(max_horForce, max_vertForce).magnitude;
        float speed01 = Mathf.Clamp01(velocity.magnitude / maxspeed) * 10.0f;
        Vector2 speedDirection = velocity.normalized;
        Vector3 start = transform.position;
        Vector3 end = start + (Vector3)(speedDirection * speed01);
        Debug.DrawLine(start, end, Color.blue);

        Debug.DrawRay(transform.position, rayCastDir, Color.red);
        Debug.DrawRay(hitsRes.point, -groundTarget, Color.green);



        RaycastHit2D leftWall = Physics2D.Raycast( transform.position, Vector2.left, 0.6f,LayerMask.GetMask("Ground"));

        RaycastHit2D rightWall = Physics2D.Raycast( transform.position, Vector2.right, 0.6f,LayerMask.GetMask("Ground"));

        isTouchingWall = false;
        wallDirection = 0;


        if (leftWall.collider != null)
        {
            isTouchingWall = true;
            wallDirection = -1;
        }
        else if (rightWall.collider != null)
        {
            isTouchingWall = true;
            wallDirection = 1;
        }
        if (isDashing)
            return;

        if (!wasGrounded && isGrounded && previousVerticalVelocity < -2f)
        {
            StartCoroutine(LandingSquash());
        }
        wasGrounded = isGrounded;


    }



    IEnumerator LandingSquash()
    {
        transform.localScale =
            new Vector3(1.3f, 0.7f, 1f);

        yield return new WaitForSeconds(1.0f);

        transform.localScale =
            new Vector3(1f, 1f, 1f);
    }
}
