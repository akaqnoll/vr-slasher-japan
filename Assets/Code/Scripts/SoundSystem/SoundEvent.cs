using UnityEngine;

public readonly struct SoundEvent
{
    public int SoundSourceId { get; }
    public Vector3 Position { get; }
    public float Radius { get; }
    public float Timestamp { get; }

    public SoundEvent(int soundSourceId, Vector3 position, float radius)
    {
        SoundSourceId = soundSourceId;
        Position = position;
        Radius = Mathf.Max(0f, radius);
        Timestamp = Time.time;
    }
}