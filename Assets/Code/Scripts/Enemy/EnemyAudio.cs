
using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource oneShotSource;
    [SerializeField] private AudioSource loopSource;

    [Header("Random One-Shot Clips")]
    [SerializeField] private AudioClip[] attackClips;
    [SerializeField] private AudioClip[] damageClips;
    [SerializeField] private AudioClip[] deathClips;

    [Header("State Loop Clips")]
    [SerializeField] private AudioClip chaseLoopClip;
    [SerializeField] private AudioClip fleeLoopClip;
    [SerializeField] private AudioClip roamLoopClip;

    private ITarget target;
    private AudioClip activeLoopClip;

    private void Awake()
    {
        target = GetComponent<ITarget>();

        if (oneShotSource != null) oneShotSource.playOnAwake = false;

        if (loopSource != null)
        {
            loopSource.playOnAwake = false;
            loopSource.loop = true;
        }
    }

    private void OnEnable()
    {
        if (target == null) target = GetComponent<ITarget>();
        if (target != null) target.HitReceived += HandleHitReceived;
    }

    private void OnDisable()
    {
        if (target != null) target.HitReceived -= HandleHitReceived;
        StopStateLoop();
    }

    private void HandleHitReceived(GameObject source)
    {
        PlayDamage();
    }

    public void PlayAttack()
    {
        PlayRandomClip(attackClips);
    }

    public void PlayDamage()
    {
        PlayRandomClip(damageClips);
    }

    public void PlayDeath()
    {
        StopStateLoop();
        PlayRandomClip(deathClips, true);
    }

    public void PlayChaseLoop()
    {
        SetStateLoop(chaseLoopClip);
    }

    public void PlayFleeLoop()
    {
        SetStateLoop(fleeLoopClip);
    }

    public void PlayRoamLoop()
    {
        SetStateLoop(roamLoopClip);
    }

    public void StopStateLoop()
    {
        if (loopSource == null) return;

        loopSource.Stop();
        loopSource.clip = null;
        activeLoopClip = null;
    }

    private void SetStateLoop(AudioClip clip)
    {
        if (loopSource == null) return;

        if (clip == null)
        {
            StopStateLoop();
            return;
        }

        if (activeLoopClip == clip && loopSource.isPlaying) return;

        loopSource.Stop();
        loopSource.clip = clip;
        loopSource.loop = true;
        loopSource.Play();

        activeLoopClip = clip;
    }

    private void PlayRandomClip(AudioClip[] clips, bool surviveDestroy = false)
    {
        if (clips == null || clips.Length == 0) return;
        if (!surviveDestroy && oneShotSource == null) return;

        int validCount = 0;

        foreach (AudioClip clip in clips)
        {
            if (clip != null) validCount++;
        }

        if (validCount == 0) return;

        int selectedIndex = Random.Range(0, validCount);

        foreach (AudioClip clip in clips)
        {
            if (clip == null) continue;

            if (selectedIndex-- == 0)
            {
                if (surviveDestroy)
                    AudioSource.PlayClipAtPoint(clip, transform.position);
                else
                    oneShotSource.PlayOneShot(clip);

                return;
            }
        }
    }
}
