using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NavMeshNavigation : MonoBehaviour, INavigation
{
    private NavMeshAgent agent;

    public bool HasPath => agent.hasPath;

    public bool HasReachedDestination =>
        !agent.pathPending &&
        agent.pathStatus == NavMeshPathStatus.PathComplete &&
        agent.remainingDistance <= agent.stoppingDistance;

    public bool HasValidPath =>
        !agent.pathPending &&
        agent.hasPath &&
        agent.pathStatus == NavMeshPathStatus.PathComplete;

    public bool HasPartialPath =>
        !agent.pathPending &&
        agent.hasPath &&
        agent.pathStatus == NavMeshPathStatus.PathPartial;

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

    public bool Warp(Vector3 position)
    {
        return agent.Warp(position);
    }

    public float RemainingDistance => agent.remainingDistance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public bool SetDestination(Vector3 destination)
    {
        agent.isStopped = false;
        return agent.SetDestination(destination);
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
    }
}