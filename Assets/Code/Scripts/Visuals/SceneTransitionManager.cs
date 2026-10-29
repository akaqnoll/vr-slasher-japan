using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField, Min(0f)] private float fadeDuration = 0.5f;

    private CanvasGroup canvasGroup;
    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        CreateFadeCanvas();
    }

    private void Start()
    {
        StartCoroutine(FadeTo(0f));
    }

    private void CreateFadeCanvas()
    {
        GameObject canvasObject = new GameObject("SceneTransitionCanvas");
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasObject.AddComponent<GraphicRaycaster>();

        canvasGroup = canvasObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        GameObject imageObject = new GameObject("FadeImage");
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = imageObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = imageObject.AddComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;
    }

    public void TransitionToScene(string sceneName)
    {
        if (isTransitioning) return;

        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"SceneTransitionManager: Scene '{sceneName}' is not available in Build Profiles.", this);
            return;
        }

        StartCoroutine(TransitionRoutine(sceneName));
    }

    public void RestartCurrentScene()
    {
        Debug.Log($"Рестарт сцены: {SceneManager.GetActiveScene().name}");
        TransitionToScene(SceneManager.GetActiveScene().name);
    }

    public void QuitApplication()
    {
        if (!isTransitioning)
            StartCoroutine(QuitRoutine());
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        isTransitioning = true;
        Time.timeScale = 1f;

        // Затемняем текущую сцену.
        yield return FadeTo(1f);

        // Ждём, пока полностью чёрный кадр будет отрисован.
        yield return new WaitForEndOfFrame();

        // Загружаем сцену, не разрешая ей пока активироваться.
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            Debug.LogError($"SceneTransitionManager: Could not load scene '{sceneName}'.", this);
            yield return FadeTo(0f);
            isTransitioning = false;
            yield break;
        }

        operation.allowSceneActivation = false;

        // Unity загружает сцену до точки активации.
        while (operation.progress < 0.9f)
            yield return null;

        // Убеждаемся, что экран остаётся полностью чёрным.
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        yield return new WaitForEndOfFrame();

        // Теперь разрешаем активацию загруженной сцены.
        operation.allowSceneActivation = true;

        while (!operation.isDone)
            yield return null;

        // Даём новой сцене подготовить кадр под чёрным экраном.
        yield return null;
        yield return new WaitForEndOfFrame();

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Показываем новую сцену только после её активации.
        yield return FadeTo(0f);

        isTransitioning = false;
    }

    private IEnumerator QuitRoutine()
    {
        isTransitioning = true;
        Time.timeScale = 1f;

        yield return FadeTo(1f);
        yield return new WaitForEndOfFrame();

        Application.Quit();
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;

        canvasGroup.blocksRaycasts = true;

        if (fadeDuration <= 0f)
        {
            canvasGroup.alpha = targetAlpha;
            canvasGroup.blocksRaycasts = targetAlpha > 0.001f;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            canvasGroup.blocksRaycasts = canvasGroup.alpha > 0.001f;

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        canvasGroup.blocksRaycasts = targetAlpha > 0.001f;
    }
}