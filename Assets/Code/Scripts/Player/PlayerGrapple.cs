using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerAudio))]
public class PlayerGrapple : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform grappleOrigin;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private LineRenderer grappleLine;
    [SerializeField] private GrappleProjectile hookPrefab;

    [Header("Grapple")]
    [SerializeField, Min(0f)] private float maxDistance = 30f;
    [SerializeField, Min(0f)] private float hookSpeed = 40f;
    [SerializeField, Min(0f)] private float pullSpeed = 20f;
    [SerializeField, Min(0f)] private float stopDistance = 1.5f;
    [SerializeField] private LayerMask raycastLayers = ~0;
    [SerializeField] private bool hasGrapple;

    private Vector3 grapplePointLocal;
    private GrappleTarget currentTarget;
    private GrappleProjectile activeHook;
    private PlayerAudio playerAudio;
    private bool isHookFlying;
    private bool isGrappling;
    
    private SoundEmitter soundEmitter;

    public bool IsGrappling => isGrappling;

    private void Awake()
    {
        soundEmitter = GetComponent<SoundEmitter>();
        playerAudio = GetComponent<PlayerAudio>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (grappleLine != null)
        {
            grappleLine.useWorldSpace = true;
            grappleLine.positionCount = 2;
            grappleLine.enabled = false;
        }
    }

    private void Update()
    {
        if (!isHookFlying && !isGrappling) return;

        if (activeHook == null || grappleOrigin == null)
        {
            StopGrapple(true);
            return;
        }

        if (isHookFlying)
        {
            UpdateGrappleLine(activeHook.transform.position);
            return;
        }

        if (currentTarget == null || characterController == null)
        {
            Debug.Log("000");
            StopGrapple(true);
            return;
        }

        Vector3 grapplePoint = currentTarget.transform.TransformPoint(grapplePointLocal);
        Vector3 direction = grapplePoint - transform.position;
        float distance = direction.magnitude;

        if (distance <= stopDistance)
        {
            Debug.Log("Target too far");
            StopGrapple(true);
            return;
        }

        Debug.Log("Moving character");
        characterController.Move(direction.normalized * pullSpeed * Time.deltaTime);
        UpdateGrappleLine(grapplePoint);
    }

    public void OnGrapple(InputAction.CallbackContext context)
    {
        if (!context.performed || !hasGrapple) return;

        if (isHookFlying || isGrappling)
        {
            StopGrapple();
            return;
        }

        if (grappleOrigin == null || hookPrefab == null) return;

        activeHook = Instantiate(hookPrefab, grappleOrigin.position, Quaternion.LookRotation(grappleOrigin.forward));
        activeHook.Launch(this, grappleOrigin.forward, hookSpeed, maxDistance, raycastLayers);
        isHookFlying = true;
        playerAudio.PlayGrappleLaunch();

        isHookFlying = true;

        if (grappleLine != null)
        {
            grappleLine.enabled = true;
            UpdateGrappleLine(activeHook.transform.position);
        }
    }

    public void OnHookHit(GrappleProjectile hook, GrappleTarget target, Vector3 hitPoint)
    {
        if (hook != activeHook || target == null)
        {
            if (hook != null) Destroy(hook.gameObject);
            return;
        }

        isHookFlying = false;
        isGrappling = true;
        currentTarget = target;
        grapplePointLocal = target.transform.InverseTransformPoint(hitPoint);
        
        soundEmitter?.EmitSpecial();
        UpdateGrappleLine(hitPoint);
    }

    public void OnHookFailed(GrappleProjectile hook)
    {
        if (hook != activeHook) return;

        activeHook = null;
        currentTarget = null;
        isHookFlying = false;
        isGrappling = false;

        playerAudio?.StopGrappleLoops();

        if (grappleLine != null) grappleLine.enabled = false;
    }

    private void UpdateGrappleLine(Vector3 endPoint)
    {
        if (grappleLine == null) return;

        grappleLine.SetPosition(0, grappleOrigin.position);
        grappleLine.SetPosition(1, endPoint);
    }

    private void StopGrapple(bool reachedTarget = false)
    {
        bool wasGrappling = isGrappling;

        isHookFlying = false;
        isGrappling = false;
        currentTarget = null;

        if (activeHook != null)
            activeHook.Release();

        activeHook = null;

        if (wasGrappling)
            playerAudio?.EndGrapple(reachedTarget);
        else
            playerAudio?.StopGrappleLoops();

        if (grappleLine != null)
            grappleLine.enabled = false;
    }

    public void UnlockGrapple()
    {
        hasGrapple = true;
    }

    public void RemoveGrapple()
    {
        hasGrapple = false;
        StopGrapple();
    }
}