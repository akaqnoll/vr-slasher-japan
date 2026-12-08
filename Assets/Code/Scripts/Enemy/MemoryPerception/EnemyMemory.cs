using UnityEngine;

[System.Serializable]
public class EnemyMemory
{
    public Transform Target { get; }

    public int SuccessfulAttacks;
    public int ObservedKills;
    public int SuccessfulHitsReceived;
    public float Danger;
    public Vector3 LastKnownPosition { get; private set; }
    public float TotalDamageDealtToObserver { get; private set; }
    public int SuccessfulHitsOnObserver { get; private set; }
    public float AverageDamagePerHitOnObserver => SuccessfulHitsOnObserver > 0 ? TotalDamageDealtToObserver / SuccessfulHitsOnObserver : 0f;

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

    public void RecordDamageDealtToObserver(float actualDamage)
    {
        if (actualDamage <= 0f) return;

        TotalDamageDealtToObserver += actualDamage;
        SuccessfulHitsOnObserver++;
    }
}