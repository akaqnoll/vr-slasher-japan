
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(EnemySoundEmitter))]
public class GroundMovement : EnemyMovement
{
    private NavMeshAgent agent;
    private EnemySoundEmitter soundEmitter;
    private bool hasDestination;

    [SerializeField, Min(0.05f)] private float stepInterval = 0.5f;
    private float stepTimer;

    public override bool HasReachedDestination =>
        agent != null &&
        agent.isOnNavMesh &&
        hasDestination &&
        !agent.pathPending &&
        agent.remainingDistance <= agent.stoppingDistance;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        soundEmitter = GetComponent<EnemySoundEmitter>();
    }

    private void Update()
    {
        if (agent == null || soundEmitter == null) return;

        bool isMoving = agent.isOnNavMesh &&
                        !agent.isStopped &&
                        agent.velocity.sqrMagnitude > 0.01f;

        if (!isMoving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            soundEmitter.EmitStep();
            stepTimer = stepInterval;
        }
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
