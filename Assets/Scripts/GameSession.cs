using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;
    [SerializeField] int score = 0;

    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;

    private GameObject victoryPanel;
    private TextMeshProUGUI victoryStatsText;
    private TextMeshProUGUI levelBadgeText;
    private bool isVictoryShown;

    void Awake()
    {
        int numGameSessions = FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;
        if (numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (livesText != null) livesText.text = playerLives.ToString();
        if (scoreText != null) scoreText.text = score.ToString();
        EnsureWebGLHUD();
        UpdateLevelBadge();
    }

    private void Update()
    {
        if (!isVictoryShown && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateLevelBadge();
    }

    public void ProcessPlayerDeath()
    {
        if (playerLives > 1)
        {
            TakeLife();
        }
        else
        {
            ResetGameSession();
        }
    }

    public void AddToScore(int pointsToAdd)
    {
        score += pointsToAdd;
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void ShowVictoryScreen()
    {
        EnsureWebGLHUD();
        if (victoryPanel == null)
        {
            ResetGameSession();
            return;
        }

        isVictoryShown = true;
        Time.timeScale = 0f;
        if (victoryStatsText != null)
        {
            victoryStatsText.text = $"Final Score: {score}\nLives Remaining: {playerLives}";
        }
        victoryPanel.SetActive(true);
    }

    public void RestartFromVictory()
    {
        Time.timeScale = 1f;
        isVictoryShown = false;
        ResetGameSession();
    }

    void ResetGameSession()
    {
        Time.timeScale = 1f;
        ScenePersist persist = FindAnyObjectByType<ScenePersist>();
        if (persist != null)
        {
            persist.ResetScenePersist();
        }
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }

    void TakeLife()
    {
        playerLives--;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
        if (livesText != null)
        {
            livesText.text = playerLives.ToString();
        }
    }

    private void UpdateLevelBadge()
    {
        if (levelBadgeText == null) return;
        int current = SceneManager.GetActiveScene().buildIndex + 1;
        int total = Mathf.Max(1, SceneManager.sceneCountInBuildSettings);
        levelBadgeText.text = $"LEVEL {current} / {total}   |   Move: A/D   Jump: Space   Climb: W/S   Shoot: Click   Restart: R";
    }

    private void EnsureWebGLHUD()
    {
        Canvas canvas = GetComponentInChildren<Canvas>(true);
        if (canvas == null) return;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        TMP_FontAsset font = scoreText != null ? scoreText.font : TMP_Settings.defaultFontAsset;

        if (levelBadgeText == null)
        {
            GameObject badgeObj = new GameObject("LevelAndControlsBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            badgeObj.transform.SetParent(canvas.transform, false);
            RectTransform rect = badgeObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -18f);
            rect.sizeDelta = new Vector2(1100f, 40f);

            levelBadgeText = badgeObj.GetComponent<TextMeshProUGUI>();
            if (font != null) levelBadgeText.font = font;
            levelBadgeText.fontSize = 22f;
            levelBadgeText.color = new Color(1f, 0.96f, 0.85f, 0.92f);
            levelBadgeText.alignment = TextAlignmentOptions.Center;
        }

        if (victoryPanel == null)
        {
            victoryPanel = new GameObject("VictoryOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            victoryPanel.transform.SetParent(canvas.transform, false);
            RectTransform bgRect = victoryPanel.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            victoryPanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);

            GameObject card = new GameObject("VictoryCard", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            card.transform.SetParent(victoryPanel.transform, false);
            RectTransform cardRect = card.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(560f, 360f);
            card.GetComponent<Image>().color = new Color(0.08f, 0.14f, 0.22f, 0.96f);

            GameObject titleObj = new GameObject("VictoryTitle", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            titleObj.transform.SetParent(card.transform, false);
            RectTransform tRect = titleObj.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.5f, 1f);
            tRect.anchorMax = new Vector2(0.5f, 1f);
            tRect.pivot = new Vector2(0.5f, 1f);
            tRect.anchoredPosition = new Vector2(0f, -34f);
            tRect.sizeDelta = new Vector2(480f, 60f);
            TextMeshProUGUI titleTmp = titleObj.GetComponent<TextMeshProUGUI>();
            if (font != null) titleTmp.font = font;
            titleTmp.text = "QUEST COMPLETE!";
            titleTmp.fontSize = 40f;
            titleTmp.color = new Color(1f, 0.84f, 0.32f, 1f);
            titleTmp.alignment = TextAlignmentOptions.Center;

            GameObject statsObj = new GameObject("VictoryStats", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            statsObj.transform.SetParent(card.transform, false);
            RectTransform sRect = statsObj.GetComponent<RectTransform>();
            sRect.anchorMin = new Vector2(0.5f, 0.5f);
            sRect.anchorMax = new Vector2(0.5f, 0.5f);
            sRect.anchoredPosition = new Vector2(0f, 12f);
            sRect.sizeDelta = new Vector2(460f, 110f);
            victoryStatsText = statsObj.GetComponent<TextMeshProUGUI>();
            if (font != null) victoryStatsText.font = font;
            victoryStatsText.fontSize = 28f;
            victoryStatsText.color = Color.white;
            victoryStatsText.alignment = TextAlignmentOptions.Center;

            GameObject btnObj = new GameObject("PlayAgainButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(card.transform, false);
            RectTransform bRect = btnObj.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.5f, 0f);
            bRect.anchorMax = new Vector2(0.5f, 0f);
            bRect.pivot = new Vector2(0.5f, 0f);
            bRect.anchoredPosition = new Vector2(0f, 34f);
            bRect.sizeDelta = new Vector2(240f, 58f);
            btnObj.GetComponent<Image>().color = new Color(0.16f, 0.62f, 0.38f, 1f);
            btnObj.GetComponent<Button>().onClick.AddListener(RestartFromVictory);

            GameObject btnLabelObj = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            btnLabelObj.transform.SetParent(btnObj.transform, false);
            RectTransform blRect = btnLabelObj.GetComponent<RectTransform>();
            blRect.anchorMin = Vector2.zero;
            blRect.anchorMax = Vector2.one;
            blRect.offsetMin = Vector2.zero;
            blRect.offsetMax = Vector2.zero;
            TextMeshProUGUI btnTmp = btnLabelObj.GetComponent<TextMeshProUGUI>();
            if (font != null) btnTmp.font = font;
            btnTmp.text = "PLAY AGAIN";
            btnTmp.fontSize = 24f;
            btnTmp.color = Color.white;
            btnTmp.alignment = TextAlignmentOptions.Center;

            victoryPanel.SetActive(false);
        }
    }
}
