using System.Collections.Generic;
using UnityEngine;

public class EnemyKnowledge : MonoBehaviour
{
    [SerializeField] private List<EnemyMemory> memories = new List<EnemyMemory>();
    public IReadOnlyList<EnemyMemory> Memories => memories;

    public EnemyMemory GetMemory(Transform target)
    {
        foreach (EnemyMemory memory in memories)
        {
            if (memory.Target == target) return memory;
        }

        return null;
    }

    public EnemyMemory GetOrCreateMemory(Transform target)
    {
        foreach (EnemyMemory memory in memories)
        {
            if (memory.Target == target) return memory;
        }

        EnemyMemory newMemory = new EnemyMemory(target);
        memories.Add(newMemory);

        return newMemory;
    }

    public void RemoveInvalidMemories()
    {
        memories.RemoveAll(memory => memory.Target == null);
    }

    public void RecordSuccessfulAttack(Transform attacker)
{
    if (attacker == null) return;

    GetOrCreateMemory(attacker).RecordSuccessfulAttack();
}

    public void RecordObservedKill(Transform killer)
    {
        if (killer == null) return;

        GetOrCreateMemory(killer).RecordObservedKill();
    }

    public void RecordSuccessfulHitReceived(Transform target)
    {
        if (target == null) return;

        GetOrCreateMemory(target).RecordSuccessfulHitReceived();
    }

    public void RecordObservedSuccessfulHit(Transform attacker, Transform victim, bool victimDied)
    {
        if (attacker == null || victim == null || attacker == victim) return;

        RecordSuccessfulAttack(attacker);
        RecordSuccessfulHitReceived(victim);

        if (victimDied) RecordObservedKill(attacker);
    }

    public void RecordDamageDealtToObserver(Transform attacker, float actualDamage)
    {
        if (attacker == null || actualDamage <= 0f) return;

        GetOrCreateMemory(attacker).RecordDamageDealtToObserver(actualDamage);
    }
}