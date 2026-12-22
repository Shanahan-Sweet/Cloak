using UnityEngine;

public class RigidbodyHealth : BaseHealth
{

    Rigidbody2D rigidBody;
    protected override void Awake()
    {
        base.Awake();

        rigidBody = GetComponent<Rigidbody2D>();
    }

    protected override void HitForce(HitInfo hitInfo)
    {

    }

}
