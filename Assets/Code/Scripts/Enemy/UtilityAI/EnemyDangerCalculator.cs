using UnityEngine;

public static class EnemyDangerCalculator
{
    private const float MaxSize = 2f;
    private const float MaxSuccessfulAttacks = 5f;
    private const float MaxObservedKills = 3f;
    private const float MaxSuccessfulHitsReceived = 5f;

    public static float Calculate(
        Enemy observer,
        EnemyMemory memory)
    {
        if (observer == null || memory == null || memory.Target == null) return 0f;

        Enemy target = memory.Target.GetComponent<Enemy>();

        if (target == null) return 0f;

        float sizeFactor = Mathf.Clamp01(target.Size / MaxSize);

        float attackFactor = Mathf.Clamp01((float)memory.SuccessfulAttacks / MaxSuccessfulAttacks);

        float killFactor = Mathf.Clamp01((float)memory.ObservedKills / MaxObservedKills);

        float receivedHitsFactor = Mathf.Clamp01((float)memory.SuccessfulHitsReceived / MaxSuccessfulHitsReceived);

        float totalWeight =
            observer.SizeWeight +
            observer.AttacksWeight +
            observer.KillsWeight +
            observer.ReceivedHitsWeight;

        if (totalWeight <= 0f) return 0f;

        float danger =
            sizeFactor * observer.SizeWeight +
            attackFactor * observer.AttacksWeight +
            killFactor * observer.KillsWeight -
            receivedHitsFactor * observer.ReceivedHitsWeight;

        return Mathf.Clamp01(danger / totalWeight);
    }
}