using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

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

    private Transform currentRespawnPoint;
    private PlayerController player;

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
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMusic(AudioManager.Instance.titleMusic);
        }
        else if (scene.name == gameSceneName)
        {
            player = Object.FindAnyObjectByType<PlayerController>();
            if (player != null)
            {
                GameObject startSpawn = new GameObject("InitialSpawnPoint");
                startSpawn.transform.position = player.transform.position;
                currentRespawnPoint = startSpawn.transform;

                maxHealth = player.maxHealth;
                health = player.health;
                player.score = score;
            }

            UpdateHUD();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMusic(AudioManager.Instance.gameplayMusic);
        }
        else if (scene.name == gameOverSceneName || scene.name == creditsSceneName)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMusic(AudioManager.Instance.gameOverCreditsMusic);
        }
    }

    public void StartNewGame()
    {
        lives = startingLives;
        score = 0;
        health = maxHealth;
        SceneManager.LoadScene(gameSceneName);
    }

    public void TriggerStageClear()
    {
        SceneManager.LoadScene(creditsSceneName);
    }

    public void AddScore(int points)
    {
        score += points;
        if (player != null) player.score = score;
        OnScoreChanged.Invoke(score);
    }

    public void SetCheckpoint(Transform newSpawnPoint)
    {
        currentRespawnPoint = newSpawnPoint;
    }

    public void OnPlayerDeath()
    {
        lives--;
        OnLivesChanged.Invoke(lives);

        if (lives <= 0)
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
        else if (player != null && currentRespawnPoint != null)
        {
            player.health = player.maxHealth;
            health = player.health;
            player.transform.position = currentRespawnPoint.position;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;

            CameraFollow cam = Object.FindAnyObjectByType<CameraFollow>();
            if (cam != null) cam.MoveToPlayer();

            UpdateHUD();
        }
    }

    public void UpdateHUD()
    {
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
