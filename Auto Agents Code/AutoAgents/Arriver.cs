using UnityEngine;

public class Arriver : Agent
{
    private Vector3 distance;
    [SerializeField] private GameObject target;
    [SerializeField] private float seekWeight = 1f;
    [SerializeField] private float stayInBoundsWeight = 1f;
    [SerializeField] private float lookAheadSeconds = 0.5f;

    Vector3 totalForce;

    protected override Vector3 CalcSteering()
    {
        totalForce = Vector3.zero;

        totalForce += Arrive(target) * seekWeight;
        totalForce += StayInBounds(lookAheadSeconds) * stayInBoundsWeight;

        return totalForce;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(Vector3.zero, worldBounds);


        Vector3 posPlusVelocity = transform.position + velocity;

        Gizmos.color = Color.darkRed;
        Gizmos.DrawSphere(CalcFuturePosition(lookAheadSeconds), 0.3f);
    }
}
