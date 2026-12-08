using UnityEngine;

public static class EnemyDangerCalculator
{
    private const float MaxSize = 2f;
    private const float MaxSuccessfulAttacks = 5f;
    private const float MaxObservedKills = 3f;
    private const float MaxSuccessfulHitsReceived = 5f;
    private const float MaxDamagePerHit = 20f;

    public static float Calculate(Enemy observer, EnemyMemory memory)
    {
        if (observer == null || memory == null || memory.Target == null) return 0f;

        ITarget target = memory.Target.GetComponent<ITarget>();
        if (target == null) return 0f;

        float sizeFactor = Mathf.Clamp01(target.Size / MaxSize);
        float attackFactor = Mathf.Clamp01((float)memory.SuccessfulAttacks / MaxSuccessfulAttacks);
        float killFactor = Mathf.Clamp01((float)memory.ObservedKills / MaxObservedKills);
        float receivedHitsFactor = Mathf.Clamp01((float)memory.SuccessfulHitsReceived / MaxSuccessfulHitsReceived);
        float damagePerHitFactor = Mathf.Clamp01(memory.AverageDamagePerHitOnObserver / MaxDamagePerHit);

        float totalWeight = observer.SizeWeight + observer.AttacksWeight + observer.KillsWeight + observer.ReceivedHitsWeight + observer.DamagePerHitWeight;

        if (totalWeight <= 0f) return 0f;

        float danger =
            sizeFactor * observer.SizeWeight +
            attackFactor * observer.AttacksWeight +
            killFactor * observer.KillsWeight -
            receivedHitsFactor * observer.ReceivedHitsWeight +
            damagePerHitFactor * observer.DamagePerHitWeight;

        float finalDanger = Mathf.Clamp01(danger / totalWeight);
        memory.Danger = finalDanger;
        return finalDanger;
    }

    public static bool TryCalculateSoundDanger(Enemy observer, EnemySoundMemory soundMemory, out float danger, out float freshness)
    {
        danger = 0f;
        freshness = 0f;

        if (observer == null || soundMemory == null || observer.SoundInfluenceDuration <= 0f) return false;

        float elapsedTime = Mathf.Max(0f, Time.time - soundMemory.LastHeardTime);

        if (elapsedTime >= observer.SoundInfluenceDuration) return false;

        freshness = 1f - Mathf.Clamp01(elapsedTime / observer.SoundInfluenceDuration);

        if (soundMemory.HasIdentifiedSource && soundMemory.LinkedMemory != null) danger = Calculate(observer, soundMemory.LinkedMemory);
        else danger = observer.UnidentifiedSoundDanger;

        return danger > 0f && freshness > 0f;
    }
}