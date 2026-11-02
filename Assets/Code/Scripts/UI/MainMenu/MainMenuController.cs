using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour, IDataPersistence
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueButtonText;
    [SerializeField] private string ContinueButtonTextNew = "";
    [SerializeField] private string ContinueButtonTextCont = "";

    [Header("Scenes")]
    [SerializeField] private string firstLevelSceneName = "Level1";

    private string lastCompletedLevel = "MainMenu";

    private void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        newGameButton.gameObject.SetActive(false);
        continueButtonText.text = ContinueButtonTextNew;

        continueButton.onClick.AddListener(HandleContinueButton);
    }

    private void OnDestroy()
    {
        if (continueButton != null)
            continueButton.onClick.RemoveListener(HandleContinueButton);
    }

    private bool HasSaveData()
    {
        return !string.IsNullOrWhiteSpace(lastCompletedLevel) && lastCompletedLevel != "MainMenu";
    }

    private void HandleContinueButton()
    {
        if (HasSaveData())
            ContinueGame();
        else
            StartNewGame();
    }

    private void StartNewGame()
    {
        if (DataPersistenceManager.instance == null)
        {
            Debug.LogError("MainMenuController: DataPersistenceManager was not found.", this);
            return;
        }

        DataPersistenceManager.instance.NewGame();
        DataPersistenceManager.instance.SaveGame();

        SceneManager.LoadScene(firstLevelSceneName);
    }

    private void ContinueGame()
    {
        SceneManager.LoadScene(lastCompletedLevel);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void LoadData(GameData data)
    {
        lastCompletedLevel = data.lastCompletedLevel;

        continueButtonText.text = HasSaveData() ? ContinueButtonTextCont : ContinueButtonTextNew;
    }

    public void SaveData(ref GameData data)
    {
    }
}