using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInput : MonoBehaviour
{
    [SerializeField] InputActionReference jumpAction, moveAction, attackAction;

    //variables
    Vector2 rawMoveAxis, moveAxis, lastMoveAxis = Vector2.right;
    float lastXDir = 1;
    public Vector2 MoveAxis { get { return moveAxis; } }
    public Vector2 LastMoveAxis { get { return lastMoveAxis; } }
    public float GetlastXDir { get { return lastXDir; } }
    bool isMoving;
    public bool IsMoving { get { return isMoving; } }
    float jumpInputTime, timeFromGrounded, timeFromGroundOverlap, timeFromJump;
    public bool CanJump { get { return jumpInputTime > Time.time && timeFromGrounded > Time.time && timeFromGroundOverlap > Time.time; } }
    bool holdingJump;
    public bool HoldingJump { get { return holdingJump; } }

    //Ground Detection
    [Header("Ground Detection")]
    [SerializeField] LayerMask groundMask;
    bool isGrounded;
    bool groundOverlap = false;
    public bool IsGrounded { get { return groundHit.groundHit && groundOverlap; } }

    float legSeparation = .15f;
    GroundPoint groundHit = new GroundPoint();

    public GroundPoint GrounPointInfo { get { return groundHit; } }
    public Vector2 GroundPoint { get { return groundHit.groundPoint; } }
    public Vector2 GroundNormal { get { return groundHit.groundNormal; } }


    [SerializeField] Transform[] groundPointTransform;//debug
    //Wall Jumping
    GroundPoint wallHit = new GroundPoint();
    public GroundPoint WallHit { get { return wallHit; } }
    bool isWallSliding;
    float lastWallXDir;
    public float GetlastWallXDir { get { return lastWallXDir; } }
    public bool IsWallSliding { get { return timeFromWallSlide > Time.time && !IsGrounded; } }
    float timeFromWallSlide;
    public float TimeFromWallSlide { get { return timeFromWallSlide; } }
    public bool CanWallJump { get { return jumpInputTime > Time.time && timeFromWallSlide > Time.time && !IsGrounded; } }
    [Header("Effects")]
    [SerializeField] ParticleSystem partFloorDust;
    [SerializeField] ParticleSystem partWallDust;

    [Header("Attack")]
    [SerializeField] PlayerDagger myDagger;

    //Components
    PlayerMovement moveScript;
    Rigidbody2D rigidBody;

    //Animation
    [Header("Animation")]
    [SerializeField] Avatar myAvatar;

    void Awake()
    {
        moveScript = GetComponent<PlayerMovement>();
        rigidBody = GetComponent<Rigidbody2D>();


        //Setup input
        jumpAction.action.Enable();
        moveAction.action.Enable();
        attackAction.action.Enable();
        jumpAction.action.performed += JumpAction;
        jumpAction.action.canceled += JumpCanceled;

        attackAction.action.performed += AttackAction;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    //Input
    public void JumpAction(InputAction.CallbackContext context)
    {
        PressJump();
    }

    void JumpCanceled(InputAction.CallbackContext context)
    {
        holdingJump = false;
    }
    public void AttackAction(InputAction.CallbackContext context)
    {
        myDagger.SwingBlade(LastMoveAxis);
    }
    void SetMoveAxis(Vector2 newAxis)
    {
        rawMoveAxis = newAxis;

        if (Mathf.Abs(rawMoveAxis.x) > 0.1f) lastXDir = Mathf.Sign(rawMoveAxis.x);//save last held direction

        if (rawMoveAxis.magnitude < .15f)
        {
            isMoving = false;
            moveAxis = Vector2.zero;
            return;
        }
        isMoving = true;
        moveAxis = rawMoveAxis;

        if (moveAxis.magnitude > 1) moveAxis.Normalize();

        //if (Mathf.Abs(rawMoveAxis.x) > .15f)
        lastMoveAxis = rawMoveAxis;//save last look direction
    }
    // Update is called once per frame
    void Update()
    {
        CheckGroundCollision();
        CheckGroundRaycast();

        CheckWallRaycast();

        SetMoveAxis(moveAction.action.ReadValue<Vector2>());//get axis input
    }


    //Jump
    void PressJump()
    {
        holdingJump = true;
        if (Time.timeScale != 0)
        {
            jumpInputTime = Time.time + .15f;
        }
    }

    public void ResetJump()//reset jump input
    {
        jumpInputTime = 0;
        timeFromJump = Time.time + .15f;//stop ground detection
        timeFromGrounded = 0;
        timeFromWallSlide = 0;
    }

    public void ApplyJumpForceToGround(Vector2 force)
    {

        if (groundHit.hitCollider != null && groundHit.hitCollider.TryGetComponent(out Rigidbody2D otherBody2D))
        {
            otherBody2D.AddForce(force, ForceMode2D.Impulse);
            otherBody2D.AddForceAtPosition(force, groundHit.groundPoint, ForceMode2D.Impulse);
        }

    }


    //Attacks
    void StartAttack()
    {
        //myWeapon.StartAttack(moveAxis);
        //moveScript.StartAttack();
    }

    public void AttackStrike(Vector2 attackDir)
    {
        //moveScript.AttackStrike(attackDir);
    }
    public void AttackEnded()
    {
        //moveScript.AttackEnded();
    }


    //__________________________________________Ground Detection
    void CheckGroundCollision()
    {
        Collider2D col = Physics2D.OverlapCircle((Vector2)transform.position + new Vector2(0, -0.325f), .225f, groundMask);
        if (col != null)
        {
            timeFromGroundOverlap = Time.time + .15f;
            if (!groundOverlap)
            {
                groundOverlap = true;

            }
        }
        else
        {
            if (groundOverlap)
            {
                groundOverlap = false;
            }
        }

    }
    public void CheckGroundRaycast()
    {
        float groundCheckDist = .9f;// standHeight;
        GroundPoint middleHit = DownRay((Vector2)transform.position, groundCheckDist, Vector2.down);//center
        GroundPoint leftHit = DownRay((Vector2)transform.position - Vector2.right * legSeparation, groundCheckDist, Vector2.down);
        GroundPoint rightHit = DownRay((Vector2)transform.position + Vector2.right * legSeparation, groundCheckDist, Vector2.down);

        groundHit.groundHit = leftHit.groundHit && rightHit.groundHit;

        if (!leftHit.groundHit)
            groundHit = middleHit.groundHit ? middleHit : rightHit;
        else if (!rightHit.groundHit)
            groundHit = middleHit.groundHit ? middleHit : leftHit;
        else
        {
            groundHit.groundPoint = (leftHit.groundPoint + rightHit.groundPoint) / 2;
            groundHit.groundNormal = (leftHit.groundNormal + rightHit.groundNormal) / 2;
            groundHit.groundNormal.Normalize();
        }

        //debug
        if (groundPointTransform.Length >= 2)
        {
            groundPointTransform[0].position = leftHit.groundPoint;
            groundPointTransform[1].position = groundHit.groundPoint;
            groundPointTransform[2].position = rightHit.groundPoint;
        }
        CheckForGround();//change grounded state
    }
    void CheckForGround()
    {
        //bool atGroundLevel = ((Vector2)transform.position - groundHit.groundPoint).y < StandHeight * 1f;
        if (timeFromJump < Time.time && rigidBody.linearVelocity.y < 4 && groundHit.groundHit)// && atGroundLevel)
        {
            timeFromGrounded = Time.time + .15f;
            if (!isGrounded)
            {
                isGrounded = true;
                //myAvatar.UpdateGroundedState(isGrounded);//anim
                //effects
                //partLand.Play();
                partFloorDust.Play();
            }
        }
        else if (isGrounded)//set airborne
        {
            isGrounded = false;
            partFloorDust.Stop();
            //myAvatar.UpdateGroundedState(isGrounded);//anim
        }
    }
    GroundPoint DownRay(Vector2 origin, float length, Vector2 direction, bool ignoreDot = false)
    {
        GroundPoint hitData = new GroundPoint()
        {
            groundHit = false
        };

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, length, groundMask);
        if (hit.collider)
        {
            float gDot = Vector2.Dot(Vector2.up, hit.normal);
            if (gDot > .25f || ignoreDot)//not too steep
            {
                hitData.groundHit = true;
                hitData.hitCollider = hit.collider;
                hitData.groundPoint = hit.point;
                hitData.groundNormal = hit.normal;
                hitData.groundDot = gDot;
            }
        }

        return hitData;
    }
    //Wall Detection
    public void CheckWallRaycast()
    {
        if (isMoving && timeFromJump < Time.time)
        {
            float wallCheckDist = .3f;// check distance;

            wallHit = DownRay((Vector2)transform.position + Vector2.up * .2f, wallCheckDist, Vector2.right * lastXDir, true);//top check
            if (!wallHit.groundHit)//missed
            {
                wallHit = DownRay((Vector2)transform.position, wallCheckDist, Vector2.right * lastXDir, true);//middle check
            }
            if (!wallHit.groundHit)//missed again
            {
                wallHit = DownRay((Vector2)transform.position - Vector2.up * .2f, wallCheckDist, Vector2.right * lastXDir, true);//bottom check
            }


            //debug
            if (groundPointTransform.Length >= 3)
            {
                groundPointTransform[3].position = wallHit.groundPoint;
            }
        }
        else
        {
            wallHit = new GroundPoint();//reset
        }
        CheckWallSlideState();
    }

    void CheckWallSlideState()
    {
        if (wallHit.groundHit)
        {
            timeFromWallSlide = Time.time + .2f;
            lastWallXDir = lastXDir;
            if (!isWallSliding)
            {
                isWallSliding = true;

                //Effects
                partWallDust.transform.localPosition = new Vector3(.2f * lastXDir, 0, 0);
                partWallDust.Play();
            }
        }
        else if (isWallSliding)
        {
            isWallSliding = false;
            partWallDust.Stop();
        }

    }
}
public class GroundPoint
{
    public bool groundHit = false;
    public Collider2D hitCollider;
    public Vector2 groundPoint;
    public Vector2 groundNormal;
    public float groundDot;
}