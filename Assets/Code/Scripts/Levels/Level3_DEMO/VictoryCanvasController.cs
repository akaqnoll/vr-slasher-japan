using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryCanvasController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void OnEnable()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}