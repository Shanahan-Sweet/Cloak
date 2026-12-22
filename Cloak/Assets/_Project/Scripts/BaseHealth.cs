using System;
using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    protected virtual void Awake()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {

    }



    //Reactions
    public void HitObject(HitInfo hitInfo)
    {
        HitForce(hitInfo);
        HitEffects(hitInfo);
    }
    protected virtual void HitForce(HitInfo hitInfo)
    {

    }
    protected virtual void HitEffects(HitInfo hitInfo)
    {

    }

}
[Serializable]
public class HitInfo
{
    public Vector2 direction = Vector2.zero;
    public bool hitAtPoint = false;
    public Vector2 hitPosition = Vector2.zero;
    public float power = 1;
    public float damage = 0;
}