using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    private enum PendingAction
    {
        None,
        Restart,
        MainMenu,
        Quit
    }

    [Header("UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject confirmationPanel;
    [SerializeField] private TMP_Text confirmationText;

    [Header("Input")]
    [SerializeField] private string gameplayActionMapName = "Player";
    [SerializeField] private string menuActionMapName = "UI";

    [Header("Scenes")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private PlayerInput playerInput;
    private PendingAction pendingAction;
    private bool isPaused;
    private bool externalMenuOpen;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        Time.timeScale = 1f;
        LockCursor();

        if (playerInput == null)
            Debug.LogError("PauseMenuController: PlayerInput is missing.", this);
    }

    private void Start()
    {
        SetGameplayInput(true);
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (confirmationPanel != null && confirmationPanel.activeSelf)
        {
            CloseConfirmation();
            return;
        }

        if (externalMenuOpen)
            return;

        if (isPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (isPaused)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        SetGameplayInput(false);
        UnlockCursor();
    }

    public void Resume()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        pendingAction = PendingAction.None;
        externalMenuOpen = false;
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        SetGameplayInput(true);
        LockCursor();
    }

    public void RequestRestart()
    {
        if (OpenConfirmation("Restart the level?"))
            pendingAction = PendingAction.Restart;
    }

    public void RequestMainMenu()
    {
        if (OpenConfirmation("Return to the main menu?"))
            pendingAction = PendingAction.MainMenu;
    }

    public void RequestQuit()
    {
        if (OpenConfirmation("Quit the game?"))
            pendingAction = PendingAction.Quit;
    }

    private bool OpenConfirmation(string message)
    {
        if (confirmationPanel == null)
        {
            Debug.LogError("PauseMenuController: Confirmation Panel is not assigned.", this);
            return false;
        }

        if (confirmationText != null)
            confirmationText.text = message;

        confirmationPanel.SetActive(true);
        confirmationPanel.transform.SetAsLastSibling();

        return true;
    }

    public void CloseConfirmation()
    {
        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        pendingAction = PendingAction.None;
    }

    public void ConfirmAction()
    {
        PendingAction action = pendingAction;

        if (confirmationPanel != null)
            confirmationPanel.SetActive(false);

        pendingAction = PendingAction.None;

        SceneTransitionManager transition = SceneTransitionManager.Instance;

        if (transition == null)
        {
            Debug.LogError("PauseMenuController: SceneTransitionManager was not found.", this);
            return;
        }

        switch (action)
        {
            case PendingAction.Restart:
                transition.RestartCurrentScene();
                break;

            case PendingAction.MainMenu:
                transition.TransitionToScene(mainMenuSceneName);
                break;

            case PendingAction.Quit:
                transition.QuitApplication();
                break;
        }
    }

    public void EnterExternalMenuMode()
    {
        externalMenuOpen = true;
        isPaused = true;
        Time.timeScale = 0f;

        SetGameplayInput(false);
        UnlockCursor();
    }

    private void SetGameplayInput(bool enabledState)
    {
        if (playerInput == null || playerInput.actions == null)
            return;

        string mapName = enabledState ? gameplayActionMapName : menuActionMapName;
        InputActionMap actionMap = playerInput.actions.FindActionMap(mapName, false);

        if (actionMap == null)
        {
            Debug.LogError($"PauseMenuController: Action Map '{mapName}' was not found.", this);
            return;
        }

        playerInput.SwitchCurrentActionMap(mapName);
    }

    private static void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}