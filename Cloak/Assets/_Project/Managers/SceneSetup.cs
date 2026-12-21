using Unity.VisualScripting;
using UnityEngine;

public class SceneSetup : MonoBehaviour
{
    [SerializeField] GameObject gameManagerObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (GameManager.instance == null)
        {
            Instantiate(gameManagerObject);
        }
    }
}
