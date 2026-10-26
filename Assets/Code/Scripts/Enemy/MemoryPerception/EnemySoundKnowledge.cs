using System.Collections.Generic;
using UnityEngine;

public class EnemySoundKnowledge : MonoBehaviour
{
    private readonly List<EnemySoundMemory> memories = new List<EnemySoundMemory>();

    public IReadOnlyList<EnemySoundMemory> Memories => memories;

    public void RememberSound(SoundEvent soundEvent)
    {
        EnemySoundMemory memory = memories.Find(item => item.SoundSourceId == soundEvent.SoundSourceId);

        if (memory != null)
        {
            memory.UpdateFromSound(soundEvent);
            return;
        }

        memories.Add(new EnemySoundMemory(soundEvent));
    }

    public bool TryLinkVisibleSource(SoundEvent soundEvent, Transform visibleTarget, EnemyMemory enemyMemory, float positionTolerance)
    {
        if (visibleTarget == null || enemyMemory == null) return false;

        SoundEmitter emitter = visibleTarget.GetComponentInParent<SoundEmitter>();
        if (emitter == null || emitter.SoundSourceId != soundEvent.SoundSourceId) return false;

        if (Vector3.Distance(visibleTarget.position, soundEvent.Position) > positionTolerance) return false;

        EnemySoundMemory soundMemory = memories.Find(memory => memory.SoundSourceId == soundEvent.SoundSourceId);
        if (soundMemory == null) return false;

        return soundMemory.LinkToMemory(enemyMemory);
    }

    public bool HasMemory(int soundSourceId)
    {
        return memories.Exists(memory => memory.SoundSourceId == soundSourceId);
    }
}