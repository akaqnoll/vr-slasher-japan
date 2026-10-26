
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(SoundEmitter))]
public class GroundMovement : EnemyMovement
{
    private NavMeshAgent agent;
    private SoundEmitter soundEmitter;
    private bool hasDestination;

    [SerializeField, Min(0.05f)] private float stepInterval = 0.5f;
    [SerializeField, Min(0.1f)] private float destinationSampleRadius = 2f;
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
        soundEmitter = GetComponent<SoundEmitter>();
    }

    private void Update()
    {
        if (agent == null || soundEmitter == null) return;

        bool isMoving = agent.isOnNavMesh && !agent.isStopped && agent.velocity.sqrMagnitude > 0.01f;

        if (!isMoving)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            soundEmitter.EmitStep(); // event
            // here ALSO: play stem sound, BUT i think we will play step sound WHEN the foot touches the floor - therefore in IK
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

    public override bool TryMoveTo(Vector3 destination)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return false;

        if (!NavMesh.SamplePosition(destination, out NavMeshHit hit, destinationSampleRadius, agent.areaMask)) return false;

        NavMeshPath path = new NavMeshPath();

        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete) return false;

        agent.isStopped = false;
        return agent.SetPath(path);
    }
}
