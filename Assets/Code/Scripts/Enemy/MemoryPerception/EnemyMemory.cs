using UnityEngine;

public class EnemyMemory
{
    public Transform Target { get; }

    public int SuccessfulAttacks;
    public int ObservedKills;
    public int SuccessfulHitsReceived;

    public Vector3 LastKnownPosition { get; private set; }

    public EnemyMemory(Transform target)
    {
        Target = target;
        LastKnownPosition = target.position;
    }

    public void UpdatePosition()
    {
        LastKnownPosition = Target.position;
    }

    public void RecordSuccessfulAttack()
    {
        SuccessfulAttacks++;
    }

    public void RecordObservedKill()
    {
        ObservedKills++;
    }

    public void RecordSuccessfulHitReceived()
    {
        SuccessfulHitsReceived++;
    }
}