using UnityEngine;

public class PlayerDagger : MonoBehaviour
{
    [SerializeField] Transform playerTransform, daggerSprite, attackDaggerPos;
    [SerializeField] PlayerInput pInput;
    float currentXDir;
    Vector2 targetPos, currentPos, posV;


    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void SwingBlade()
    {
        anim.SetTrigger("Attack");
    }

    public void EndAttack()
    {

    }


    // Update is called once per frame
    void Update()
    {

    }

    void LateUpdate()
    {
        currentXDir = Mathf.MoveTowards(currentXDir, pInput.GetlastXDir, Time.deltaTime * 4);

        targetPos = playerTransform.position + new Vector3(-.6f * currentXDir, .4f, 0);


        MoveToTargetPos();//move
    }

    void MoveToTargetPos()
    {
        currentPos = Vector2.SmoothDamp(currentPos, targetPos, ref posV, .1f);

        daggerSprite.position = currentPos;
    }
}
