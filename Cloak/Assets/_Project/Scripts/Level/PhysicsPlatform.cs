using UnityEngine;

public class PhysicsPlatform : MonoBehaviour
{

    [SerializeField] float upRotationTorque = 50;
    Vector2 upDirection;

    //components
    Rigidbody2D rigidBody;

    void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upDirection = transform.up;//save up direction
    }

    // Physics Update
    void FixedUpdate()
    {
        FlipUpright(upDirection, upRotationTorque);
    }

    //Forces
    public void FlipUpright(Vector2 pointTarget, float rotationTorque)
    {
        Quaternion rot = Quaternion.FromToRotation(transform.up, pointTarget);
        rigidBody.AddTorque(rot.z * rotationTorque);
    }
}
