using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    #region Tunable Parameters
    [Header("Scene Names")]
    public string titleSceneName = "TitleScene";
    public string gameSceneName = "GameScene";
    public string gameOverSceneName = "GameOverScene";
    public string creditsSceneName = "CreditsScene";

    [Header("Player Stats")]
    public int startingLives = 3;
    public int lives = 3;
    public int score = 0;
    public int maxHealth = 10;
    public int health = 10;

    [Header("HUD Events")]
    public UnityEvent<int> OnLivesChanged = new UnityEvent<int>();
    public UnityEvent<int> OnScoreChanged = new UnityEvent<int>();
    public UnityEvent<int> OnHealthChanged = new UnityEvent<int>();
    #endregion

    #region Properties & State
    private Vector3 savedCheckpointPos;
    private bool hasCheckpoint = false;
    private PlayerController player;
    #endregion

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;

        if (scene.name == titleSceneName)
        {
            hasCheckpoint = false;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMusic(AudioManager.Instance.titleMusic);
            }
        }
        else if (scene.name == gameSceneName)
        {
            player = Object.FindAnyObjectByType<PlayerController>();
            if (player != null)
            {
                if (hasCheckpoint)
                {
                    player.transform.position = savedCheckpointPos;
                    CameraFollow cam = Object.FindAnyObjectByType<CameraFollow>();
                    if (cam != null) cam.MoveToPlayer();
                }

                maxHealth = player.maxHealth;
                health = player.health;
                player.score = score;
            }

            UpdateHUD();

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMusic(AudioManager.Instance.gameplayMusic);
            }
        }
        else if (scene.name == gameOverSceneName || scene.name == creditsSceneName)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMusic(AudioManager.Instance.gameOverCreditsMusic);
            }
        }
    }

    public void StartNewGame()
    {
        lives = startingLives;
        score = 0;
        health = maxHealth;
        hasCheckpoint = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void TriggerStageClear()
    {
        hasCheckpoint = false;
        SceneManager.LoadScene(creditsSceneName);
    }

    public void AddScore(int points)
    {
        score += points;
        if (player != null) player.score = score;
        OnScoreChanged.Invoke(score);
    }

    public void SetCheckpoint(Vector3 newSpawnPos)
    {
        savedCheckpointPos = newSpawnPos;
        hasCheckpoint = true;
    }

    public void OnPlayerDeath()
    {
        lives--;
        health = 0;

        if (lives <= 0)
        {
            hasCheckpoint = false;
            SceneManager.LoadScene(gameOverSceneName);
        }
        else
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }

    public void UpdateHUD()
    {
        if (player == null) player = Object.FindAnyObjectByType<PlayerController>();

        if (player != null)
        {
            health = Mathf.Max(0, player.health);
            maxHealth = player.maxHealth;
        }

        OnLivesChanged.Invoke(lives);
        OnScoreChanged.Invoke(score);
        OnHealthChanged.Invoke(health);
    }
}