using System;

public static class SoundSystem
{
    public static event Action<SoundEvent> SoundEmitted;

    public static void ReportSound(SoundEvent soundEvent)
    {
        SoundEmitted?.Invoke(soundEvent);
    }
}