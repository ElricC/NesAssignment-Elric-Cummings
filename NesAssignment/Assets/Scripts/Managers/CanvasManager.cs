using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    private enum MenuType
    {
        MainMenu,
        CreditsMenu,
        PauseMenu,
        None
    }

    [Header("Menu & Scene Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("In-Game HUD UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text livesText;

    [Header("Optional Sub-Menu Panels")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject creditsMenu;
    [SerializeField] private GameObject pauseMenu;

    void Start()
    {
        if (startButton)
            startButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                if (GameManager.Instance != null) GameManager.Instance.StartNewGame();
                else SceneManager.LoadScene("GameScene");
            });

        if (creditsButton)
            creditsButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                SceneManager.LoadScene("CreditsScene");
            });

        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);

        if (backButton)
            backButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                SetMenu(MenuType.MainMenu);
            });

        if (resumeButton)
            resumeButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                SetMenu(MenuType.None);
            });

        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                Time.timeScale = 1f;
                SceneManager.LoadScene("TitleScene");
            });

        // Subscribe to GameManager UnityEvents for dynamic HUD updates
        if (GameManager.Instance != null)
        {
            if (livesText)
            {
                livesText.text = $"P-{GameManager.Instance.lives:D2}";
                GameManager.Instance.OnLivesChanged.AddListener((lives) => livesText.text = $"P-{lives:D2}");
            }

            if (scoreText)
            {
                scoreText.text = $"SCORE-{GameManager.Instance.score:D6}";
                GameManager.Instance.OnScoreChanged.AddListener((score) => scoreText.text = $"SCORE-{score:D6}");
            }

            if (healthText)
            {
                healthText.text = $"PLAYER HP: {GameManager.Instance.health}/{GameManager.Instance.maxHealth}";
                GameManager.Instance.OnHealthChanged.AddListener((hp) =>
                    healthText.text = $"PLAYER HP: {hp}/{GameManager.Instance.maxHealth}");
            }
        }
    }

    void Update()
    {
        if (!pauseMenu) return;

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                SetMenu(MenuType.None);
            }
            else
            {
                SetMenu(MenuType.PauseMenu);
            }
        }
    }

    void PlayClickSFX()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    void QuitButtonClicked()
    {
        PlayClickSFX();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (startButton) startButton.onClick.RemoveAllListeners();
        if (creditsButton) creditsButton.onClick.RemoveAllListeners();
        if (quitButton) quitButton.onClick.RemoveAllListeners();
        if (backButton) backButton.onClick.RemoveAllListeners();
        if (resumeButton) resumeButton.onClick.RemoveAllListeners();
        if (mainMenuButton) mainMenuButton.onClick.RemoveAllListeners();

        if (GameManager.Instance != null)
        {
            if (livesText) GameManager.Instance.OnLivesChanged.RemoveAllListeners();
            if (scoreText) GameManager.Instance.OnScoreChanged.RemoveAllListeners();
            if (healthText) GameManager.Instance.OnHealthChanged.RemoveAllListeners();
        }
    }

    void SetMenu(MenuType type)
    {
        if (mainMenu) mainMenu.SetActive(type == MenuType.MainMenu);
        if (creditsMenu) creditsMenu.SetActive(type == MenuType.CreditsMenu);
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);

        Time.timeScale = type == MenuType.PauseMenu ? 0f : 1f;
    }
}