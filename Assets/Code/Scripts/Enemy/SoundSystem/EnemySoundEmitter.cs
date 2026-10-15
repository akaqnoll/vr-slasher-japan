
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemySoundEmitter : MonoBehaviour
{
    private static int nextSoundSourceId = 1;
    private int soundSourceId;

    public int SoundSourceId => soundSourceId;

    [Header("Sound radii")]
    [SerializeField, Min(0f)] private float stepRadius = 5f;
    [SerializeField, Min(0f)] private float attackRadius = 10f;
    [SerializeField, Min(0f)] private float damageRadius = 8f;
    [SerializeField, Min(0f)] private float specialRadius = 15f;

    private void Awake()
    {
        soundSourceId = nextSoundSourceId++;
    }

    //emit step shouldnt be here it should be directly in the groundmovement but calling for EmitSound stepradius
    //or разделение приват/публик
    public void EmitStep()
    {
        //Debug.Log($"{name}: emitting step at {transform.position}", this);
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
        EnemySoundEvent soundEvent = new EnemySoundEvent(soundSourceId, transform.position, radius);
        EnemySoundSystem.ReportSound(soundEvent);
    }
}
