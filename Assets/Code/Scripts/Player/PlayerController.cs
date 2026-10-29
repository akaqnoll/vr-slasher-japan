using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(SoundEmitter))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 7f;
    [SerializeField, Min(0f)] private float sprintSpeed = 11f;

    [Header("Jump")]
    [SerializeField, Min(0f)] private float jumpHeight = 2f;

    [Header("Air Dash")]
    [SerializeField, Min(0)] private int maxAirDashes = 1;
    [SerializeField, Min(0f)] private float airDashSpeed = 18f;
    [SerializeField, Min(0f)] private float airDashDuration = 0.18f;

    [Header("Look")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float maxLookAngle = 85f;
    [SerializeField] private PlayerGrapple playerGrapple;

    [Header("Footsteps")]
    [SerializeField, Min(0.05f)] private float stepInterval = 0.5f;
    private SoundEmitter soundEmitter;
    private PlayerAudio playerAudio;
    private float stepTimer;

    [Header("Death")]
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private PauseMenuController pauseMenuController;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isDead;

    private CharacterController characterController;
    private Vector2 moveInput;
    private float verticalVelocity;
    private float cameraPitch;
    private bool dashHeld;
    private int remainingAirDashes;
    private float airDashTimer;
    private Vector3 airDashDirection;
    private bool wasGrounded;

    public int RemainingAirDashes => remainingAirDashes;
    public bool IsSprinting => characterController != null && characterController.isGrounded && dashHeld;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        wasGrounded = characterController.isGrounded;
        remainingAirDashes = maxAirDashes;
        soundEmitter = GetComponent<SoundEmitter>();
        playerAudio = GetComponent<PlayerAudio>();
        if (deathPanel != null) deathPanel.SetActive(false);
        //if (playerGrapple == null) playerGrapple = GetComponent<PlayerGrapple>();
    }

    private void Update()
    {
        UpdateMovement();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        Vector2 lookInput = context.ReadValue<Vector2>();

        transform.Rotate(Vector3.up * lookInput.x * mouseSensitivity);

        cameraPitch -= lookInput.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);

        if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (playerGrapple != null && playerGrapple.IsGrappling) return;
        if (!context.performed || !characterController.isGrounded) return;

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y);
        playerAudio?.PlayJump();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (playerGrapple != null && playerGrapple.IsGrappling)
        {
            if (context.canceled)
            {
                dashHeld = false;
                airDashTimer = 0f;
            }
            return;
        }

        if (context.started) dashHeld = true;
        if (context.performed) TryStartAirDash();

        if (context.canceled)
        {
            dashHeld = false;
            airDashTimer = 0f;
        }
    }

    private void UpdateMovement()
    {
        bool grounded = characterController.isGrounded;
        if (playerGrapple != null && playerGrapple.IsGrappling)
        {
            verticalVelocity = 0f;
            airDashTimer = 0f;
            dashHeld = false;
            stepTimer = 0f;

            
            if (grounded && !wasGrounded) OnLanded();
            wasGrounded = grounded;
            return;
        }

        if (grounded) airDashTimer = 0f;
        if (grounded && verticalVelocity < 0f) verticalVelocity = -2f;
        else verticalVelocity += Physics.gravity.y * Time.deltaTime;

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        Vector3 horizontalVelocity;

        if (!grounded && airDashTimer > 0f)
        {
            horizontalVelocity = airDashDirection * airDashSpeed;
            airDashTimer = Mathf.Max(0f, airDashTimer - Time.deltaTime);
        }
        else
        {
            float currentSpeed = grounded && dashHeld ? sprintSpeed : moveSpeed;
            horizontalVelocity = direction * currentSpeed;
        }

        Vector3 velocity = horizontalVelocity;
        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);
        bool groundedAfterMove = characterController.isGrounded;

        Vector3 actualHorizontalVelocity = characterController.velocity;
        actualHorizontalVelocity.y = 0f;

        if (groundedAfterMove && actualHorizontalVelocity.sqrMagnitude > 0.01f)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                soundEmitter.EmitStep();
                stepTimer = stepInterval;
            }
        }
        else stepTimer = 0f;

        if (groundedAfterMove && !wasGrounded) OnLanded();
        wasGrounded = groundedAfterMove;
    }

    private void TryStartAirDash()
    {
        if (characterController.isGrounded || remainingAirDashes <= 0 || airDashDuration <= 0f) return;

        Vector3 direction = transform.right * moveInput.x + transform.forward * moveInput.y;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) direction = transform.forward;

        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;

        airDashDirection = direction.normalized;
        airDashTimer = airDashDuration;
        remainingAirDashes--;
        playerAudio?.PlayDash();
    }

    public void RestoreAirDash()
    {
        remainingAirDashes = Mathf.Min(remainingAirDashes + 1, maxAirDashes);
    }

    public void RestoreAllAirDashes()
    {
        remainingAirDashes = maxAirDashes;
    }

    private void OnLanded()
    {
        RestoreAllAirDashes();
        playerAudio?.PlayLanding();
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        moveInput = Vector2.zero;
        dashHeld = false;
        airDashTimer = 0f;

        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
            deathPanel.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogError("PlayerController: Death Panel is not assigned.", this);
        }

        if (pauseMenuController != null)
        {
            pauseMenuController.EnterExternalMenuMode();
        }
        else
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.LogError("PlayerController: Pause Menu Controller is not assigned.", this);
        }
    }

    public void RestartFromDeath()
    {
        if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.RestartCurrentScene();
        else Debug.LogError("PlayerController: SceneTransitionManager was not found.", this);
    }

    public void ReturnToMainMenuFromDeath()
    {
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.TransitionToScene(mainMenuSceneName);
        else
            Debug.LogError("PlayerController: SceneTransitionManager was not found.", this);
    }
}