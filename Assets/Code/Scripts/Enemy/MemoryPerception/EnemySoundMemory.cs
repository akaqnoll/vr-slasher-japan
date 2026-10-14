using UnityEngine;

public class EnemySoundMemory
{
    public int SoundSourceId { get; }
    public Vector3 LastKnownPosition { get; private set; }
    public float Radius { get; private set; }
    public float LastHeardTime { get; private set; }
    public EnemyMemory LinkedMemory { get; private set; }

    public bool HasIdentifiedSource => LinkedMemory != null;

    public EnemySoundMemory(EnemySoundEvent soundEvent)
    {
        SoundSourceId = soundEvent.SoundSourceId;
        UpdateFromSound(soundEvent);
    }

    public void UpdateFromSound(EnemySoundEvent soundEvent)
    {
        if (soundEvent.SoundSourceId != SoundSourceId)  return;

        LastKnownPosition = soundEvent.Position;
        Radius = soundEvent.Radius;
        LastHeardTime = soundEvent.Timestamp;
    }

    public bool LinkToMemory(EnemyMemory memory)
    {
        if (memory == null) return false;
        if (LinkedMemory != null && LinkedMemory != memory) return false;

        LinkedMemory = memory;
        return true;
    }
}