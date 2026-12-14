using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectInteractor : MonoBehaviour
{
    [SerializeField] private float interactDistance = 5.0f;
    [SerializeField] private LayerMask interactLayers;

    public void OnAttack(InputAction.CallbackContext ctx)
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
                if (hit.collider.gameObject.CompareTag("Respawn"))
                {
                    jumpingMushroom jp = gameObject.AddComponent<jumpingMushroom>();
                    jp.jumpMushroom();
                }
                if (hit.collider.gameObject.CompareTag("Finish"))
                {
                    smallMushroom sm = gameObject.AddComponent<smallMushroom>();
                    sm.makeSmall();
                }
                if (hit.collider.gameObject.CompareTag("MainCamera"))
                {
                    bigMushroom bg = gameObject.AddComponent<bigMushroom>();
                    bg.makeBig();
                }
            }
        }
    }
}
