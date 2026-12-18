using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CanvasManager : MonoBehaviour
{
    #region Component References
    [Header("Menu & Scene Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button mainMenuButton;

    [Header("InGame HUD UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text livesText;
    #endregion

    void Start()
    {
        if (startButton)
        {
            startButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                if (GameManager.Instance != null) GameManager.Instance.StartNewGame();
                else SceneManager.LoadScene("GameScene");
            });
        }

        if (creditsButton)
        {
            creditsButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                SceneManager.LoadScene("CreditsScene");
            });
        }

        if (quitButton)
        {
            quitButton.onClick.AddListener(QuitButtonClicked);
        }

        if (mainMenuButton)
        {
            mainMenuButton.onClick.AddListener(() =>
            {
                PlayClickSFX();
                Time.timeScale = 1f;
                SceneManager.LoadScene("TitleScene");
            });
        }

        if (GameManager.Instance != null)
        {
            if (livesText)
            {
                livesText.text = $"P-{GameManager.Instance.lives:D2}";
                GameManager.Instance.OnLivesChanged.AddListener(UpdateLivesText);
            }

            if (scoreText)
            {
                scoreText.text = $"SCORE-{GameManager.Instance.score:D6}";
                GameManager.Instance.OnScoreChanged.AddListener(UpdateScoreText);
            }

            if (healthText)
            {
                healthText.text = $"PLAYER HP: {GameManager.Instance.health}/{GameManager.Instance.maxHealth}";
                GameManager.Instance.OnHealthChanged.AddListener(UpdateHealthText);
            }
        }
    }

    void UpdateLivesText(int newLives)
    {
        if (livesText) livesText.text = $"P-{newLives:D2}";
    }

    void UpdateScoreText(int newScore)
    {
        if (scoreText) scoreText.text = $"SCORE-{newScore:D6}";
    }

    void UpdateHealthText(int newHealth)
    {
        if (healthText && GameManager.Instance != null)
        {
            healthText.text = $"PLAYER HP: {newHealth}/{GameManager.Instance.maxHealth}";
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

    void OnDestroy()
    {
        if (startButton) startButton.onClick.RemoveAllListeners();
        if (creditsButton) creditsButton.onClick.RemoveAllListeners();
        if (quitButton) quitButton.onClick.RemoveAllListeners();
        if (mainMenuButton) mainMenuButton.onClick.RemoveAllListeners();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLivesChanged.RemoveListener(UpdateLivesText);
            GameManager.Instance.OnScoreChanged.RemoveListener(UpdateScoreText);
            GameManager.Instance.OnHealthChanged.RemoveListener(UpdateHealthText);
        }
    }
}