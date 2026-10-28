using System;
using UnityEngine;

public static class TargetDeathEvents
{
    public static event Action TargetDied;

    public static void ReportDeath()
    {
        TargetDied?.Invoke();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetEvents()
    {
        TargetDied = null;
    }
}