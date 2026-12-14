using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableObject : MonoBehaviour
{
    [SerializeField]
    private Material objectM;

     public void OnHit()
    {
        Debug.Log("Object Hit");
        
    }
}
