using System.Collections.Generic;
using UnityEngine;

public static class SoundSystem
{
    public static void ReportSound(SoundEvent soundEvent)
    {
        Collider[] colliders = Physics.OverlapSphere(soundEvent.Position, soundEvent.Radius, ~0, QueryTriggerInteraction.Ignore);

        HashSet<EnemyPerception> notifiedListeners = new HashSet<EnemyPerception>();

        foreach (Collider otherCollider in colliders)
        {
            EnemyPerception perception = otherCollider.GetComponentInParent<EnemyPerception>();
            if (perception == null) continue;
            if (!notifiedListeners.Add(perception)) continue;

            SoundEmitter listenerEmitter = perception.GetComponentInParent<SoundEmitter>();

            // The source cannot hear its own sound.
            if (listenerEmitter != null && listenerEmitter.SoundSourceId == soundEvent.SoundSourceId) continue;

            float distance = Vector3.Distance(perception.transform.position, soundEvent.Position);
            if (distance > soundEvent.Radius) continue;

            perception.HearSound(soundEvent);
        }
    }
}