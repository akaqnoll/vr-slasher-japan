using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Player Audio")]
    [SerializeField] private AudioSource oneShotSource;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip[] dashClips;
    [SerializeField] private AudioClip[] landingClips;
    [SerializeField] private AudioClip[] damageClips;

    [Header("Grapple Audio Sources")]
    [SerializeField] private AudioSource grappleOneShotSource;
    [SerializeField] private AudioSource grappleFlightLoopSource;
    [SerializeField] private AudioSource grapplePullLoopSource;

    [Header("Grapple Clips")]
    [SerializeField] private AudioClip grappleLaunchClickClip;
    [SerializeField] private AudioClip[] grappleFlightWinchClips;
    [SerializeField] private AudioClip grappleAttachClickClip;
    [SerializeField] private AudioClip[] grapplePullWinchClips;
    [SerializeField] private AudioClip grappleCompletedClip;
    [SerializeField] private AudioClip grappleReleasedClip;

    private ITarget target;

    private void Awake()
    {
        if (oneShotSource == null)
            oneShotSource = GetComponent<AudioSource>();

        if (oneShotSource != null)
            oneShotSource.playOnAwake = false;

        ConfigureLoopSource(grappleFlightLoopSource);
        ConfigureLoopSource(grapplePullLoopSource);

        if (grappleOneShotSource != null)
            grappleOneShotSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        target = GetComponent<ITarget>();

        if (target != null)
            target.HitReceived += HandleHitReceived;
    }

    private void OnDisable()
    {
        if (target != null)
            target.HitReceived -= HandleHitReceived;

        StopGrappleLoops();
    }

    private void ConfigureLoopSource(AudioSource source)
    {
        if (source == null) return;

        source.playOnAwake = false;
        source.loop = true;
    }

    private void HandleHitReceived(GameObject source)
    {
        PlayDamage();
    }

    public void PlayJump()
    {
        if (jumpClip != null && oneShotSource != null)
            oneShotSource.PlayOneShot(jumpClip);
    }

    public void PlayDash()
    {
        PlayRandomClip(dashClips);
    }

    public void PlayLanding()
    {
        PlayRandomClip(landingClips);
    }

    public void PlayDamage()
    {
        PlayRandomClip(damageClips);
    }

    public void PlayGrappleLaunch()
    {
        PlayGrappleOneShot(grappleLaunchClickClip);
        PlayRandomLoop(grappleFlightLoopSource, grappleFlightWinchClips);
    }

    public void BeginGrapplePull()
    {
        StopLoop(grappleFlightLoopSource);
        PlayGrappleOneShot(grappleAttachClickClip);
        PlayRandomLoop(grapplePullLoopSource, grapplePullWinchClips);
    }

    public void StopGrappleFlightLoop()
    {
        StopLoop(grappleFlightLoopSource);
    }

    public void EndGrapple(bool reachedTarget)
    {
        StopGrappleLoops();
        PlayGrappleOneShot(reachedTarget ? grappleCompletedClip : grappleReleasedClip);
    }

    public void StopGrappleLoops()
    {
        StopLoop(grappleFlightLoopSource);
        StopLoop(grapplePullLoopSource);
    }

    private void PlayGrappleOneShot(AudioClip clip)
    {
        if (clip != null && grappleOneShotSource != null)
            grappleOneShotSource.PlayOneShot(clip);
    }

    private void PlayRandomLoop(AudioSource source, AudioClip[] clips)
    {
        if (source == null) return;

        StopLoop(source);

        AudioClip clip = GetRandomClip(clips);
        if (clip == null) return;

        source.clip = clip;
        source.loop = true;
        source.Play();
    }

    private void StopLoop(AudioSource source)
    {
        if (source == null) return;

        source.Stop();
        source.clip = null;
    }

    private void PlayRandomClip(AudioClip[] clips)
    {
        if (oneShotSource == null) return;

        AudioClip clip = GetRandomClip(clips);
        if (clip != null)
            oneShotSource.PlayOneShot(clip);
    }

    private AudioClip GetRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return null;

        int validCount = 0;

        foreach (AudioClip clip in clips)
        {
            if (clip != null) validCount++;
        }

        if (validCount == 0) return null;

        int selectedIndex = Random.Range(0, validCount);

        foreach (AudioClip clip in clips)
        {
            if (clip == null) continue;

            if (selectedIndex-- == 0)
                return clip;
        }

        return null;
    }
}