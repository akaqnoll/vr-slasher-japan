using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    private static int nextSoundSourceId = 1;
    private int soundSourceId;
    private ITarget target;

    public int SoundSourceId => soundSourceId;

    private void Awake()
    {
        soundSourceId = nextSoundSourceId++;
        target = GetComponent<ITarget>();
    }

    private void OnEnable()
    {
        if (target != null)
            target.HitReceived += HandleHitReceived;
    }

    private void OnDisable()
    {
        if (target != null)
            target.HitReceived -= HandleHitReceived;
    }

    public void EmitStep()
    {
        EmitSound();
    }

    public void EmitAttack()
    {
        EmitSound();
    }

    public void EmitTookDamage()
    {
        EmitSound();
    }

    public void EmitSpecial()
    {
        EmitSound();
    }

    private void EmitSound()
    {
        SoundSystem.ReportSound(new SoundEvent(soundSourceId, transform.position));
    }

    private void HandleHitReceived(GameObject source)
    {
        EmitTookDamage();
    }
}