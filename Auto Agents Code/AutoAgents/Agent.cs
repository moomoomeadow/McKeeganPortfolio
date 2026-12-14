using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Agent : MonoBehaviour
{
    protected Vector3 steeringForce;
    protected Vector3 velocity;
    protected Vector3 accel;
    protected Vector3 mousePos;
    protected Vector3 wanderTarget;

    [SerializeField]
    private float maxSpeed;

    [SerializeField]
    private Rigidbody2D rBody;

    [SerializeField] 
    protected Vector3 worldBounds;

    protected abstract Vector3 CalcSteering();

    public Vector3 Velocity { get { return velocity; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        accel = Vector3.zero;

        steeringForce = CalcSteering();
        accel += steeringForce;

        Vector3 nextPosition = transform.position;

        velocity += accel * Time.fixedDeltaTime;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        nextPosition += velocity * Time.fixedDeltaTime;

        rBody.MovePosition(nextPosition);
    }

    protected Vector3 CalcFuturePosition(float seconds)
    {
        Vector3 velocityTimesTime = velocity * seconds;
        return transform.position + velocityTimesTime;
    }

    protected Vector3 Seek(Vector3 targetPos)
    {
        Vector3 desiredVelocity = targetPos - transform.position;
        desiredVelocity = desiredVelocity.normalized * maxSpeed;

        return desiredVelocity - velocity;
    }


    protected Vector3 StayInBounds(float secondsAhead)
    {
        Vector3 futurePos = CalcFuturePosition(secondsAhead);

        if (futurePos.x > worldBounds.x / 2f ||
           futurePos.x < -worldBounds.x / 2f ||
           futurePos.y > worldBounds.y / 2f ||
           futurePos.y < -worldBounds.y / 2f)
        {
            return Seek(Vector3.zero);
        }
        return Vector3.zero;
    }

    protected Vector3 Arrive(Vector3 targetPos, float distance)
    {
        Vector3 desiredVelocity = targetPos - transform.position;

        if (desiredVelocity.magnitude > distance)
        {
            desiredVelocity = desiredVelocity.normalized * maxSpeed;
        } else if(desiredVelocity.magnitude < distance)
        {
            desiredVelocity = desiredVelocity.normalized * 1.20f;
        }
        return desiredVelocity - velocity;
    }

    protected Vector3 Arrive(GameObject target)
    {
        return Arrive(target.transform.position, 4.0f);
    }

    protected Vector3 Flee(Vector3 fleeTarget)
    {
        Vector3 desiredVelocity = transform.position - fleeTarget;
        desiredVelocity = desiredVelocity.normalized * maxSpeed;
        return desiredVelocity - velocity;
    }

    protected Vector3 Flee(GameObject fleeTarget)
    {
        return Flee(fleeTarget.transform.position);
    }

    protected Vector3 Alignment(Vector3 targetVelocity, bool clampToMaxSpeed = false)
    {
        if (clampToMaxSpeed)
        {
            targetVelocity = Vector3.ClampMagnitude(targetVelocity, maxSpeed);
        }
        return targetVelocity - velocity;
    }

    protected Vector3 Separate(Agent[] nearby, float radius)
    {
        Vector3 separateForce = Vector3.zero;

        for (int i = 0; i < nearby.Length; i++)
        {
            float dist = Vector2.Distance
                (transform.position, nearby[i].transform.position);

            float forceInverse = 1.0f - (dist / radius);

            separateForce += Flee(nearby[i].transform.position) * forceInverse;
        }

        separateForce = Vector3.ClampMagnitude(separateForce, maxSpeed);

        return separateForce;
    }

    protected Vector3 Wander(float jitter, float secondsAhead, float radius)
    {
        Vector3 futurePos = CalcFuturePosition(secondsAhead);

        jitter *= Time.fixedDeltaTime;

        wanderTarget.x += Random.Range(-jitter, jitter);
        wanderTarget.y += Random.Range(-jitter, jitter);

        wanderTarget = wanderTarget.normalized * radius;

        Vector3 targetInFront = futurePos + wanderTarget;

        return Seek(targetInFront);
    }

    public void OnDrawGizmosSelected()
    {
    }
}
