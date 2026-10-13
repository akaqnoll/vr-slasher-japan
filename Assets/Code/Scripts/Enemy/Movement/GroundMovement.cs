using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class GroundMovement : EnemyMovement
{
    private NavMeshAgent agent;
    private bool hasDestination;

    public override bool HasReachedDestination =>
    agent != null &&
    agent.isOnNavMesh &&
    hasDestination &&
    !agent.pathPending &&
    agent.remainingDistance <= agent.stoppingDistance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public override void MoveTo(Vector3 destination)
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.isStopped = false;
        hasDestination = agent.SetDestination(destination);
    }

    public override void Stop()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        agent.isStopped = true;
    }
}