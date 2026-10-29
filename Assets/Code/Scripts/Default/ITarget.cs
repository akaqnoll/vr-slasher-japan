using System;
using UnityEngine;

public interface ITarget
{
    Transform TargetTransform { get; }
    float CurrentHealth { get; }
    float MaxHealth { get; }
    bool IsAlive { get; }
    float Size { get; }
    event Action<GameObject> HitReceived;

    void TakeDamage(float damage, GameObject source);
}