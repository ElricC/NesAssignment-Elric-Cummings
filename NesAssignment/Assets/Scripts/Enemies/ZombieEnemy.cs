using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ZombieEnemy : MonoBehaviour
{
    [Header("Stats & Movement")]
    public int health = 1;
    public int contactDamage = 2;
    public float moveSpeed = 2.5f;
    public int scoreValue = 100;
    public float activationDistance = 14f;
    public LayerMask groundLayer;

    [Header("Detection")]
    public Transform wallCheck;
    public Transform ledgeCheck;
    public float checkDistance = 0.3f;

    private Rigidbody2D rb;
    private Transform player;
    private int moveDirection = -1;
    private float turnCooldown = 0f;
    private bool hasActivated = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        UpdateFacing();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        if (!hasActivated)
        {
            bool sameFloor = Mathf.Abs(player.position.y - transform.position.y) < 6f;
            bool withinX = Mathf.Abs(player.position.x - transform.position.x) <= activationDistance;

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

        bool hitWall = wallCheck != null && Physics2D.Raycast(wallCheck.position, Vector2.right * moveDirection, checkDistance, groundLayer);
        bool atLedge = ledgeCheck != null && !Physics2D.Raycast(ledgeCheck.position, Vector2.down, checkDistance + 0.5f, groundLayer);

        if ((hitWall || atLedge) && turnCooldown <= 0f)
        {
            moveDirection *= -1;
            UpdateFacing();
            turnCooldown = 0.25f;
        }
    }

    void UpdateFacing()
    {
        float scaleX = (moveDirection < 0) ? 1f : -1f;
        transform.localScale = new Vector3(scaleX, 1f, 1f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Whip"))
        {
            health -= 1;
            if (health <= 0)
            {
                if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);
                Destroy(gameObject);
            }
        }
        else if (collision.CompareTag("Player"))
        {
            PlayerController pc = collision.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage(contactDamage);
        }
    }
}
