using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemyMovement))]
public class NavMeshNavigation : MonoBehaviour, INavigation
{
    private NavMeshAgent agent;
    private EnemyMovement movement;

    private bool hasDestination;

    public bool HasPath => agent.hasPath;

    public bool HasValidPath =>
        !agent.pathPending &&
        agent.hasPath &&
        agent.pathStatus == NavMeshPathStatus.PathComplete;

    public bool HasPartialPath =>
        !agent.pathPending &&
        agent.hasPath &&
        agent.pathStatus == NavMeshPathStatus.PathPartial;

    public bool HasReachedDestination =>
        hasDestination &&
        !agent.pathPending &&
        agent.pathStatus == NavMeshPathStatus.PathComplete &&
        agent.remainingDistance <= agent.stoppingDistance;

    public bool IsMoving =>
        agent.velocity.sqrMagnitude > 0.01f;

    public float Speed
    {
        get => agent.speed;
        set => agent.speed = value;
    }

    public float StoppingDistance
    {
        get => agent.stoppingDistance;
        set => agent.stoppingDistance = value;
    }

    public Vector3 Velocity => agent.velocity;

    public float Acceleration
    {
        get => agent.acceleration;
        set => agent.acceleration = value;
    }

    public float AngularSpeed
    {
        get => agent.angularSpeed;
        set => agent.angularSpeed = value;
    }

    public float RemainingDistance => agent.remainingDistance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        movement = GetComponent<EnemyMovement>();

        agent.updatePosition = false;
    }

    private void Update()
    {
        movement.Move(agent.desiredVelocity);

        agent.nextPosition = transform.position;
    }

    public bool SetDestination(Vector3 destination)
    {
        agent.isStopped = false;

        hasDestination = agent.SetDestination(destination);

        return hasDestination;
    }

    public void Stop()
    {
        agent.isStopped = true;
    }

    public void Resume()
    {
        agent.isStopped = false;
    }

    public void ResetPath()
    {
        agent.ResetPath();
        hasDestination = false;
    }

    public bool Warp(Vector3 position)
    {
        if (!agent.Warp(position))
            return false;

        transform.position = position;
        agent.nextPosition = transform.position;

        return true;
    }

    public bool TryGetValidPosition(Vector3 position, float horizontalRange, float verticalRange, out Vector3 validPosition)
    {
        validPosition = default;

        if (horizontalRange < 0f || verticalRange < 0f)
            return false;

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        float sampleDistance = Mathf.Max(verticalRange, 0.1f);

        float bestDistance = float.MaxValue;
        bool foundPosition = false;

        for (float x = -horizontalRange; x <= horizontalRange; x += 0.5f)
        {
            for (float z = -horizontalRange; z <= horizontalRange; z += 0.5f)
            {
                Vector2 horizontalOffset = new Vector2(x, z);

                if (horizontalOffset.sqrMagnitude >
                    horizontalRange * horizontalRange)
                {
                    continue;
                }

                Vector3 samplePosition = position + new Vector3(x, 0f, z);

                if (!NavMesh.SamplePosition(
                    samplePosition,
                    out NavMeshHit hit,
                    sampleDistance,
                    filter))
                {
                    continue;
                }

                float horizontalDistance = Vector2.Distance(
                    new Vector2(position.x, position.z),
                    new Vector2(hit.position.x, hit.position.z)
                );

                float verticalDistance = Mathf.Abs(position.y - hit.position.y);

                if (horizontalDistance > horizontalRange ||
                    verticalDistance > verticalRange)
                {
                    continue;
                }

                float distance = (hit.position - position).sqrMagnitude;

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    validPosition = hit.position;
                    foundPosition = true;
                }
            }
        }

        return foundPosition;
    }
}
