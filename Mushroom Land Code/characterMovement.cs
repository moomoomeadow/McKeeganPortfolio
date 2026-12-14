using UnityEngine;
using UnityEngine.InputSystem;

public class characterMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 1.0f;

    private Vector3 playerMovement;

    [SerializeField]
    private float downSnapDistance = 2.0f;

    [SerializeField]
    private LayerMask walkableLayers;

    private float height;

    [SerializeField]
    private float heightComp = 0.1f;
    private Rigidbody rBody;

    [SerializeField]
    private float jumpStrength = 100.0f;
    private bool isGrounded;

    void Awake()
    {
        height = GetComponent<CapsuleCollider>().height / 2.0f;
        rBody = GetComponent<Rigidbody>();
        isGrounded = true;
    }

    public void onMove(InputAction.CallbackContext ctx)
    {
        playerMovement = ctx.ReadValue<Vector2>();
        playerMovement.z = playerMovement.y;
        playerMovement.y = 0;
    }

    private void FixedUpdate()
    {
        Vector3 groundNormal = Vector3.up;

        RaycastHit hit;
        if (isGrounded && Physics.Raycast(transform.position, Vector3.down, out hit, downSnapDistance, walkableLayers))
        {
            groundNormal = hit.normal;

        }

        Vector3 projectForwards = Vector3.ProjectOnPlane(transform.forward, groundNormal).normalized;
        Vector3 projectRight = Vector3.ProjectOnPlane(transform.right, groundNormal).normalized;


        Vector3 pos = transform.position;
        pos += projectRight * playerMovement.x * moveSpeed * Time.fixedDeltaTime;
        pos += projectForwards * playerMovement.z * moveSpeed * Time.fixedDeltaTime;
        transform.position = pos;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && isGrounded)
        {
            isGrounded = false;
            rBody.AddForce(Vector3.up * jumpStrength);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if(((1 << other.gameObject.layer) & walkableLayers) != 0)
        {
            isGrounded = true;
        }
    }
}
