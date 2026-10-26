
using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    private static int nextSoundSourceId = 1;
    private int soundSourceId;
    private ITarget target;

    public int SoundSourceId => soundSourceId;

    [Header("Sound radii")]
    [SerializeField, Min(0f)] private float stepRadius = 5f;
    [SerializeField, Min(0f)] private float attackRadius = 10f;
    [SerializeField, Min(0f)] private float damageRadius = 8f;
    [SerializeField, Min(0f)] private float specialRadius = 15f;

    private void Awake()
    {
        soundSourceId = nextSoundSourceId++;
        target = GetComponent<ITarget>();
    }

    //emit step shouldnt be here it should be directly in the groundmovement but calling for EmitSound stepradius
    //or разделение приват/публик
    public void EmitStep()
    {
        EmitSound(stepRadius);
    }

    public void EmitAttack()
    {
        EmitSound(attackRadius);
    }

    public void EmitTookDamage()
    {
        EmitSound(damageRadius);
    }

    public void EmitSpecial()
    {
        EmitSound(specialRadius);
    }

    private void EmitSound(float radius)
    {
        SoundEvent soundEvent = new SoundEvent(soundSourceId, transform.position, radius);
        SoundSystem.ReportSound(soundEvent);
    }

    private void OnEnable()
    {
        if (target != null) target.HitReceived += HandleHitReceived;
    }

    private void OnDisable()
    {
        if (target != null) target.HitReceived -= HandleHitReceived;
    }

    private void HandleHitReceived(GameObject source)
    {
        EmitTookDamage();
    }
}
