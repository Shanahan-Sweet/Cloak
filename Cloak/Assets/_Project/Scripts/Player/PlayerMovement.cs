using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public enum PlayerState
    {
        DefaultMovement,
        Stunned,
        AnimSequence
    }
    public PlayerState currentState;//Components


    [Header("Variables")]
    [SerializeField] float moveSpd = 10;
    [SerializeField] float jumpHeight = 10, standRotationTorque = 15;
    float playerControl = 1;
    float GetPlayerControl { get { return Mathf.Clamp01(playerControl); } }
    float timeFromJump;
    [Header("Materials")]
    [SerializeField] PhysicsMaterial2D moveMat;
    [SerializeField] PhysicsMaterial2D idleMat;

    [Header("Debug")]
    //Debug
    [SerializeField] Transform directionTrans;

    //static reference
    PlayerInput inputScript;
    Rigidbody2D rigidBody;
    public static PlayerMovement instance;

    void Awake()
    {
        instance = this;

        inputScript = GetComponent<PlayerInput>();
        rigidBody = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {
        switch (currentState)
        {
            case PlayerState.DefaultMovement: MoveUpdate(); break;
        }

        //Test
        if (transform.position.y < -10)
        {
            print("Reset Position");
            transform.position = new Vector2(Mathf.Clamp(transform.position.x, -10, 10), 8);
        }
    }

    private void FixedUpdate()
    {
        switch (currentState)
        {
            case PlayerState.DefaultMovement: MoveFixed(); break;
        }
    }
    void MoveUpdate()
    {
        CheckForJump();
        CheckForJumpRelease();


    }

    void MoveFixed()
    {
        SetPhysicsMaterial();

        ResetPlayerControl();

        if (inputScript.IsWallSliding)
        {
            WallSlide();
        }
        else
        {
            MoveWalk();
        }

        FlipUpright(Vector2.up, standRotationTorque);


    }
    void MoveWalk()
    {

        float airControl = inputScript.IsGrounded ? 1 : .75f;

        Vector2 moveDir = GetMoveDirection();
        rigidBody.AddForce(moveDir * inputScript.MoveAxis.x * moveSpd * GetPlayerControl * airControl);
        //add drag
        ApplyXDrag(inputScript.IsGrounded, 6 * GetPlayerControl * airControl);
    }
    void WallSlide()
    {
        Vector2 moveDir = new Vector2(inputScript.GetlastWallXDir, 0);
        rigidBody.AddForce(moveDir * Mathf.Abs(inputScript.MoveAxis.x) * moveSpd * GetPlayerControl * .7f);
        //add drag
        ApplyXDrag(rigidBody.linearVelocity.y < 0, 6 * GetPlayerControl);
    }


    //Jump
    void CheckForJump()
    {
        if (inputScript.CanJump)//can jump
        {
            Jump();//was close to ground or has pressed jump
        }
        else if (inputScript.CanWallJump)
        {
            WallJump();//wallJump
        }
    }
    void CheckForJumpRelease()
    {
        if (!inputScript.HoldingJump && timeFromJump > Time.time && timeFromJump < Time.time + .2f)//reduce jump height
        {
            timeFromJump = 0;//rest timer
            if (rigidBody.linearVelocity.y > 4f) rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, 4f);
        }
    }
    void Jump()
    {
        inputScript.ResetJump();
        timeFromJump = Time.time + .25f;
        rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, jumpHeight);

        inputScript.ApplyJumpForceToGround(Vector2.down * 4);
    }

    void WallJump()
    {
        inputScript.ResetJump();
        timeFromJump = Time.time + .35f;
        //playerControl = .4f;

        Vector2 jumpDirection = new Vector2(-inputScript.GetlastWallXDir, 2).normalized;

        rigidBody.linearVelocity = jumpDirection * jumpHeight;

        inputScript.ApplyJumpForceToGround(-jumpDirection * 4);
    }


    //Swing Attack
    public void SwingAttack(Vector2 direction, int xDir)
    {
        rigidBody.AddTorque(xDir * -.25f, ForceMode2D.Impulse);
        rigidBody.AddForce(new Vector2(direction.x * 1, 0), ForceMode2D.Impulse);//X force
    }

    //Forces
    void ResetPlayerControl()
    {
        if (playerControl >= 1) return;

        playerControl = Mathf.MoveTowards(playerControl, 1, Time.deltaTime * 2);
    }

    void SetPhysicsMaterial()
    {
        if (Mathf.Abs(inputScript.MoveAxis.x) < .15f)
        {
            rigidBody.sharedMaterial = idleMat;//stop sliding
            return;
        }
        rigidBody.sharedMaterial = moveMat;//no friction
    }

    public void FlipUpright(Vector2 pointTarget, float rotationTorque)
    {
        Quaternion rot = Quaternion.FromToRotation(transform.up, pointTarget);
        rigidBody.AddTorque(rot.z * rotationTorque);
    }
    void ApplyXDrag(bool yDrag, float drag = 6)
    {
        rigidBody.AddForce(new Vector2(-rigidBody.linearVelocity.x * drag, 0));//X drag
        if (yDrag)//is grounded
        {
            rigidBody.AddForce(new Vector2(0, -rigidBody.linearVelocity.y * drag));//Y drag
        }
    }
    Vector2 GetMoveDirection()
    {
        //return Vector2.right;
        return inputScript.IsGrounded ? Quaternion.AngleAxis(-90, Vector3.forward) * inputScript.GroundNormal : Vector2.right;
    }
}
