using UnityEngine;

public class LevelCompleteMenu : MonoBehaviour, IDataPersistence
{
    [Header("UI")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private PauseMenuController pauseMenu;

    [Header("Next Level")]
    [SerializeField] private string nextLevelSceneName;

    private void Awake()
    {
        if (resultsPanel != null)
            resultsPanel.SetActive(false);
    }

    public void ShowResults()
    {
        if (resultsPanel == null)
        {
            Debug.LogError("LevelCompleteMenu: Results Panel is not assigned.", this);
            return;
        }

        resultsPanel.SetActive(true);

        if (pauseMenu != null)
            pauseMenu.EnterExternalMenuMode();
        else
            Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ContinueToNextLevel()
    {
        if (SceneTransitionManager.Instance == null)
        {
            Debug.LogError("LevelCompleteMenu: SceneTransitionManager was not found.", this);
            return;
        }

        if (DataPersistenceManager.instance == null)
        {
            Debug.LogError("LevelCompleteMenu: DataPersistenceManager was not found.", this);
            return;
        }

        if (string.IsNullOrWhiteSpace(nextLevelSceneName))
        {
            Debug.LogError("LevelCompleteMenu: Next Level Scene Name is empty.", this);
            return;
        }

        DataPersistenceManager.instance.SaveGame();

        SceneTransitionManager.Instance.TransitionToScene(nextLevelSceneName);
    }

    public void RestartLevel()
    {
        if (pauseMenu != null) pauseMenu.RequestRestart();
    }

    public void ReturnToMainMenu()
    {
        if (pauseMenu != null) pauseMenu.RequestMainMenu();
    }

    public void LoadData(GameData data)
    {
        return;
    }

    public void SaveData(ref GameData data)
    {
        data.lastCompletedLevel = nextLevelSceneName;
    }
}