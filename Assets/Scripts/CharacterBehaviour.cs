using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterBehaviour : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] float jumpForce;
    private Rigidbody2D rb2d;
    private Vector2 moveInput;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;

    private bool jump;
    public bool groundCheck;
    private bool usedDash;
    private float dashTimer;
    private float dashCD;
    private float dashDirection;

    private void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        dashAction = InputSystem.actions.FindAction("Sprint");
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        if (jumpAction.WasPerformedThisFrame() && groundCheck)
        {
            jump = true;
            groundCheck = false;
        }
        else if (Physics2D.Raycast(transform.position, Vector2.down, 0.515f, LayerMask.GetMask("Ground")))
        {
            groundCheck = true;
            usedDash = false;
        }
        if (dashAction.WasPerformedThisFrame() && !usedDash && Time.time>dashCD)
        {
            usedDash = true;
            dashCD = Time.time + 2.5f;
            dashTimer = 0.375f;
            dashDirection = moveInput.x;

            rb2d.constraints = (RigidbodyConstraints2D)6;
        }
        if (dashTimer>0)
        {
            transform.Translate(dashDirection * Vector2.right * 2.25f * moveSpeed * Time.deltaTime);
            dashTimer -= Time.deltaTime;
            if (dashTimer<=0)
            {
                rb2d.constraints = (RigidbodyConstraints2D)4;
            }
            
        }
        else
        {
            transform.Translate(moveInput * Vector2.right * moveSpeed * Time.deltaTime);

        }
    }

    private void FixedUpdate()
    {
        //transform.Translate(moveInput * Vector2.right * moveSpeed * Time.deltaTime);
        if (jump)
        {
            rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jump = false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * 0.515f);
    }
}

//InputSystem.actions.FindAction("Move");
/**
 *     public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log(moveInput);
    }

    public void OnMove()
    {
        Debug.Log("is this working " );
    }

    public void Attack(InputAction.CallbackContext context)
    {
        //moveInput = context.ReadValue<Vector2>();
        //Debug.Log(moveInput);
    }

    public void Test(InputAction.CallbackContext context)
    {
        Debug.Log("fuck me right in the pussy");
        //moveInput = context.ReadValue<Vector2>();
        //Debug.Log(moveInput);
    }
    public void Jump(InputAction.CallbackContext context)
    {
        jumpInput = context.action.triggered;
        Debug.Log("jump wtf");
        //moveInput = context.ReadValue<Vector2>();
        //Debug.Log(moveInput);
    }

    public void Dash(InputAction.CallbackContext context)
    {
        //moveInput = context.ReadValue<Vector2>();
        //Debug.Log(moveInput);
    }


    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        Debug.Log("fuck me");
    }
*/
