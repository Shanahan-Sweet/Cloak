using System;
using UnityEngine;

public class PlayerDagger : MonoBehaviour
{
    bool attacking = false;

    [SerializeField] Transform playerTransform, daggerSprite, attackDaggerPos;
    [SerializeField] PlayerInput pInput;
    float currentXDir;
    Vector2 targetPos, currentPos, posV;


    [SerializeField] Animator anim;
    [SerializeField] ParticleSystem partSwing;

    void Awake()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void SwingBlade()
    {
        if (attacking) return;
        attacking = true;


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
            targetPos = playerTransform.position + new Vector3(-.6f * currentXDir, .4f, 0);
        }
        else
        {
            targetPos = attackDaggerPos.position;
        }
        currentPos = Vector2.SmoothDamp(currentPos, targetPos, ref posV, attacking ? .05f : .1f);

        daggerSprite.position = currentPos;
    }
}
