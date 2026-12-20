using System;
using UnityEngine;

public class PlayerDagger : MonoBehaviour
{
    bool attacking = false;

    [SerializeField] Transform playerTransform, daggerSprite, attackDaggerPos, weaponRotation;
    [SerializeField] PlayerInput pInput;
    float currentXDir;
    Vector2 targetPos, currentPos, posV;


    [SerializeField] Animator anim;
    [SerializeField] ParticleSystem partSwing;

    [SerializeField] PlayerMovement moveScript;

    void Awake()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void SwingBlade(Vector2 swingDirection)
    {
        if (attacking) return;
        attacking = true;

        //ApplyForces
        moveScript.SwingAttack(swingDirection, Mathf.RoundToInt(pInput.GetlastXDir));

        //rotate to target direction
        float rotZ = Mathf.Atan2(swingDirection.y, swingDirection.x) * Mathf.Rad2Deg;
        Quaternion newAngle = Quaternion.AngleAxis(rotZ, Vector3.forward);
        float t = 1 - Mathf.Pow(0.5f, Time.deltaTime * 3f);//2.6f
        weaponRotation.rotation = newAngle;

        //flip attack
        anim.transform.localScale = new Vector3(1, pInput.GetlastXDir, 1);

        //Effects and animation
        anim.SetTrigger("Attack");
        partSwing.Play();
    }

    public void EndAttack()
    {
        attacking = false;

        currentXDir = 0;
    }


    // Update is called once per frame
    void Update()
    {

    }

    void LateUpdate()
    {
        currentXDir = Mathf.MoveTowards(currentXDir, pInput.GetlastXDir, Time.deltaTime * 4);




        MoveToTargetPos();//move
    }

    void MoveToTargetPos()
    {
        if (!attacking)
        {
            targetPos = playerTransform.position + new Vector3(-.6f * currentXDir, .4f + Mathf.Sin(Time.time) * .1f, 0);
        }
        else
        {
            targetPos = attackDaggerPos.position;
        }
        currentPos = Vector2.SmoothDamp(currentPos, targetPos, ref posV, attacking ? .05f : .1f);

        daggerSprite.position = currentPos;
    }
}
