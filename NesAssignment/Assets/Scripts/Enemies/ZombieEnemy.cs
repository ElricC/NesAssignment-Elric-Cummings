using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ZombieEnemy : MonoBehaviour
{
    #region Component References
    private Rigidbody2D rb;
    private BoxCollider2D bc;
    private Transform playerTransform;
    #endregion

    #region Tunable Parameters
    [Header("Stats & Movement")]
    public int health = 1;
    public int contactDamage = 2;
    public float moveSpeed = 2.5f;
    public int scoreValue = 100;
    public float activationDistance = 10f;
    public LayerMask groundLayer;

    [Header("Enemy Loot Drops")]
    public GameObject[] possibleDrops;
    [Range(0f, 1f)] public float dropChance = 0.25f;

    [Header("Detection")]
    public float wallCheckDistance = 0.35f;
    public float ledgeCheckDistance = 0.35f;
    #endregion

    #region Properties & State
    private int moveDirection = -1;
    private float turnCooldown = 0f;
    private bool hasActivated = false;
    #endregion

    void Start()
    {
        Physics2D.queriesHitTriggers = false;
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
        rb.freezeRotation = true;
        UpdateFacing();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    void FixedUpdate()
    {
        if (playerTransform == null) return;

        if (!hasActivated)
        {
            bool sameFloor = Mathf.Abs(playerTransform.position.y - transform.position.y) < 6f;
            bool withinX = Mathf.Abs(playerTransform.position.x - transform.position.x) <= activationDistance;

            if (sameFloor && withinX)
            {
                hasActivated = true;
            }
            else
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                return;
            }
        }

        if (turnCooldown > 0f) turnCooldown -= Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);

        float frontX = (moveDirection < 0) ? bc.bounds.min.x - 0.05f : bc.bounds.max.x + 0.05f;
        Vector2 wallOrigin = new Vector2(frontX, bc.bounds.center.y);
        Vector2 ledgeOrigin = new Vector2(frontX, bc.bounds.min.y + 0.05f);

        RaycastHit2D wallHit = Physics2D.Raycast(wallOrigin, Vector2.right * moveDirection, wallCheckDistance, groundLayer);
        bool hitSolidWall = wallHit.collider != null && wallHit.collider.GetComponent<EdgeCollider2D>() == null;
        bool hasGroundAhead = Physics2D.Raycast(ledgeOrigin, Vector2.down, ledgeCheckDistance, groundLayer);

        if ((hitSolidWall || !hasGroundAhead) && turnCooldown <= 0f)
        {
            FlipDirection();
        }
    }

    void FlipDirection()
    {
        moveDirection *= -1;
        UpdateFacing();
        turnCooldown = 0.3f;
    }

    void UpdateFacing()
    {
        float scaleX = (moveDirection < 0) ? 1f : -1f;
        transform.localScale = new Vector3(scaleX, 1f, 1f);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (turnCooldown > 0f) return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if ((moveDirection < 0 && contact.normal.x > 0.5f) ||
                (moveDirection > 0 && contact.normal.x < -0.5f))
            {
                FlipDirection();
                break;
            }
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