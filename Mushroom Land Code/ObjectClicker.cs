using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectClicker : MonoBehaviour
{
    [SerializeField] private float interactDistance = 5.0f;
    [SerializeField] private LayerMask interactLayers;



    public void OnFire(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            RaycastHit hit;
            bool hitAnObject = Physics.Raycast(
                transform.position,
                transform.forward,
                out hit,
                interactDistance,
                interactLayers);

            if (hitAnObject)
            {
                InteractableObject interactable = hit.collider.gameObject.GetComponent<InteractableObject>();
                interactable.OnHit();
            }
        }
    }
}
