using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ZombieEnemy : MonoBehaviour
{
    [Header("Stats & Movement")]
    public int health = 1;
    public int contactDamage = 2;
    public float moveSpeed = 2.5f;
    public int scoreValue = 100;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    [Header("Detection")]
    public Transform wallCheck;
    public Transform ledgeCheck;
    public float checkDistance = 0.3f;

    private Rigidbody2D rb;
    private int moveDirection = -1; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        UpdateFacing();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);


        bool hitWall = wallCheck != null && Physics2D.Raycast(wallCheck.position, Vector2.right * moveDirection, checkDistance, groundLayer | wallLayer);
        bool atLedge = ledgeCheck != null && !Physics2D.Raycast(ledgeCheck.position, Vector2.down, checkDistance + 0.5f, groundLayer);

        if (hitWall || atLedge)
        {
            moveDirection *= -1;
            UpdateFacing();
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
                PlayerController player = Object.FindAnyObjectByType<PlayerController>();
                if (player != null) player.score += scoreValue;
                Destroy(gameObject);
            }
        }
        else if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage(contactDamage);
        }
    }
}
