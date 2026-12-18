using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class BatEnemy : MonoBehaviour
{
    [Header("Stats & Wave Flight")]
    public int health = 1;
    public int contactDamage = 2;
    public float flySpeed = 3.5f;
    public float waveFrequency = 4f;
    public float waveAmplitude = 0.6f;
    public int scoreValue = 200;
    public float activationDistance = 12f;

    private float startY;
    private float timer;
    private Transform player;
    private int flyDirection = -1;
    private bool hasActivated = false;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        startY = transform.position.y;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        if (!hasActivated)
        {
            if (Mathf.Abs(player.position.x - transform.position.x) <= activationDistance)
            {
                hasActivated = true;
            }
            else
            {
                return;
            }
        }

        timer += Time.deltaTime;
        float newX = transform.position.x + (flyDirection * flySpeed * Time.deltaTime);
        float newY = startY + Mathf.Sin(timer * waveFrequency) * waveAmplitude;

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