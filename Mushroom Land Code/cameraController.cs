using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class cameraController : MonoBehaviour
{
    [SerializeField]
    private float xSpeed = 1.0f;
    [SerializeField]
    private float ySpeed = 1.0f;
    [SerializeField]
    private GameObject body;

    private float yRot;

    private void Awake()
    {
        yRot = transform.rotation.eulerAngles.x;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnLook(InputAction.CallbackContext ctx) {
        Vector2 lookInput = ctx.ReadValue<Vector2>();

        if(lookInput.x != 0)
        {
            body.transform.Rotate(0f, lookInput.x * xSpeed, 0f);
        }

        if (lookInput.y != 0)
        {
            Vector3 eulerAngles = transform.eulerAngles;
            if (lookInput.y < 0 && yRot < 89
                || lookInput.y > 0 && yRot > -89)
            {
                yRot += -lookInput.y * ySpeed;
                transform.Rotate(-lookInput.y * ySpeed, 0f, 0f);
            }
        }
    }
}
