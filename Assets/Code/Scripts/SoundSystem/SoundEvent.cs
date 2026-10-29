using UnityEngine;

public readonly struct SoundEvent
{
    public int SoundSourceId { get; }
    public Vector3 Position { get; }
    public float Timestamp { get; }

    public SoundEvent(int soundSourceId, Vector3 position)
    {
        SoundSourceId = soundSourceId;
        Position = position;
        Timestamp = Time.time;
    }
}