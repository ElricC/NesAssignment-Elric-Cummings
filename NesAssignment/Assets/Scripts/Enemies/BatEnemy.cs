using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class BatEnemy : MonoBehaviour
{
    #region Component References
    private Transform player;
    private Camera mainCam;
    #endregion

    #region Tunable Parameters
    [Header("Stats & Flight")]
    public int health = 1;
    public int contactDamage = 2;
    public float moveSpeed = 3.5f;
    public float waveFrequency = 4.0f;
    public float waveAmplitude = 0.6f;
    public int scoreValue = 200;

    [Header(" Enemy Loot Drops")]
    public GameObject[] possibleDrops;
    [Range(0f, 1f)] public float dropChance = 0.25f;
    #endregion

    #region Properties & State
    private float startY;
    private bool hasActivated = false;
    private float flightTimer = 0f;
    #endregion

    void Start()
    {
        startY = transform.position.y;
        mainCam = Camera.main;
        GetComponent<BoxCollider2D>().isTrigger = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        if (!hasActivated)
        {
            if (mainCam == null) mainCam = Camera.main;
            if (mainCam == null) return;

            Vector3 viewPos = mainCam.WorldToViewportPoint(transform.position);
            bool onCurrentFloor = viewPos.y >= -0.05f && viewPos.y <= 1.05f;
            bool justOffScreenX = viewPos.x >= -0.05f && viewPos.x <= 1.05f;

            if (onCurrentFloor && justOffScreenX)
            {
                hasActivated = true;
            }
            else
            {
                return;
            }
        }

        flightTimer += Time.deltaTime;
        float newX = transform.position.x - moveSpeed * Time.deltaTime;
        float newY = startY + Mathf.Sin(flightTimer * waveFrequency) * waveAmplitude;

        transform.position = new Vector3(newX, newY, transform.position.z);

        if (transform.position.x < player.position.x - 16f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Whip"))
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.enemyHitSFX);

            health -= 1;
            if (health <= 0)
            {
                if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);

                if (possibleDrops != null && possibleDrops.Length > 0 && dropChance >= Random.value)
                {
                    int randomIndex = Random.Range(0, possibleDrops.Length);
                    if (possibleDrops[randomIndex] != null)
                    {
                        Instantiate(possibleDrops[randomIndex], transform.position, Quaternion.identity);
                    }
                }

                Destroy(gameObject);
            }
        }
        else
        {
            HandlePlayerContact(collision);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        HandlePlayerContact(collision);
    }

    void HandlePlayerContact(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController pc = collision.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage(contactDamage);
        }
    }
}