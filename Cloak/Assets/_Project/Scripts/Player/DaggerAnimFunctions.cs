using System;
using UnityEngine;

public class DaggerAnimFunctions : MonoBehaviour
{
    [SerializeField]
    PlayerDagger daggerScript;
    public void EndAttack()
    {
        daggerScript.EndAttack();
    }
}
