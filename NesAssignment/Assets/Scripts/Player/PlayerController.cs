using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    #region Tunable Parameters
    public float moveSpeed = 6f;
    public float jumpForce = 12f;
  public float invulnerableDuration = 1.0f;
    public LayerMask groundLayer;

    [Header("Whip Combat")]
    public GameObject whipHitbox;
    public float whipActiveDelay = 0.12f;
    public float whipActiveDuration = 0.12f;

    [Header("Health & Powerups")]
    public int maxHealth = 10;
    public float initialPowerupDuration = 5f;
    public float speedPowerupMultiplier = 1.5f;
    #endregion

    #region Component References
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private Animator anim;
    #endregion

    #region Getters and Setters
    private int _health;
    public int health
    {
        get { return _health; }
        set
        {
            if (value > maxHealth)
            {
                _health = maxHealth;
            }
            else if (value <= 0)
            {
                _health = 0;
                Respawn();
            }
            else
            {
                _health = value;
            }

            Debug.Log($"Health changed to {_health}");
        }
    }

    private int _score = 0;
    public int score
    {
        get { return _score; }
        set
        {
            value = Mathf.Max(0, value);
            _score = value;
        }
    }
    #endregion

    #region Properties
    private bool isGrounded = false;
    private bool isAttacking = false;
    private float currentPowerupDuration = 0f;
    private float initialMoveSpeed;
    private bool isInvulnerable = false;
    private Vector3 checkpointPosition;

    private Coroutine whipCoroutine = null;
    private Coroutine speedPowerupCoroutine = null;
    #endregion

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb.freezeRotation = true;

        initialMoveSpeed = moveSpeed;
        _health = maxHealth;
        checkpointPosition = transform.position;

        if (whipHitbox != null)
            whipHitbox.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        CheckGround();

  
        float moveX = Input.GetAxisRaw("Horizontal");
        bool jumpPressed = Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.W);
        bool fireInput = Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.J);

        Collider2D groundHit = Physics2D.OverlapBox(
           new Vector2(bc.bounds.center.x, bc.bounds.min.y),
           new Vector2(bc.bounds.size.x * 0.85f, 0.2f),
           0f,
           groundLayer
       );

        bool onStair = isGrounded && groundHit != null && groundHit.GetComponent<EdgeCollider2D>() != null;

        if (onStair && moveX == 0f && !isAttacking)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.gravityScale = 3f; 
        }

     
        if (isAttacking && isGrounded)
        {
            rb.linearVelocityX = 0f;
        }
        else
        {
            rb.linearVelocityX = moveX * moveSpeed;

            if (jumpPressed && isGrounded && !isAttacking)
            {
                isGrounded = false;
                rb.linearVelocityY = 0f;
                rb.AddForceY(jumpForce, ForceMode2D.Impulse);
            }

            if (moveX != 0f && !isAttacking)
            {
                SpriteFlip(moveX);
            }
        }

        if (fireInput && !isAttacking)
        {
            if (whipCoroutine != null) StopCoroutine(whipCoroutine);
            whipCoroutine = StartCoroutine(WhipAttackCoroutine());
        }


        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isAttacking", isAttacking);
        anim.SetFloat("moveX", Mathf.Abs(moveX));
        anim.SetFloat("YVel", rb.linearVelocityY);
    }

    void CheckGround()
    {
        Vector2 footPosition = new Vector2(bc.bounds.center.x, bc.bounds.min.y);
        Vector2 footBoxSize = new Vector2(bc.bounds.size.x * 0.85f, 0.15f);
        isGrounded = Physics2D.OverlapBox(footPosition, footBoxSize, 0f, groundLayer);
    }

    void SpriteFlip(float moveX)
    {
        float dir = (moveX < 0f) ? 1f : -1f;
        transform.localScale = new Vector3(dir, 1f, 1f);
    }

    IEnumerator WhipAttackCoroutine()
    {
        isAttacking = true;
        anim.SetTrigger("attack");

        yield return new WaitForSeconds(whipActiveDelay);
        if (whipHitbox != null) whipHitbox.SetActive(true);

        yield return new WaitForSeconds(whipActiveDuration);
        if (whipHitbox != null) whipHitbox.SetActive(false);

        isAttacking = false;
        whipCoroutine = null;
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        health -= damage;
        StartCoroutine(InvulnerabilityFlash());
    }

    IEnumerator InvulnerabilityFlash()
    {
        isInvulnerable = true;
        float elapsed = 0f;
        while (elapsed < invulnerableDuration)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }
        sr.enabled = true;
        isInvulnerable = false;
    }
    public void SpeedPowerup()
    {
        if (speedPowerupCoroutine != null)
        {
            StopCoroutine(speedPowerupCoroutine);
            speedPowerupCoroutine = null;
            moveSpeed = initialMoveSpeed;
        }

        speedPowerupCoroutine = StartCoroutine(SpeedPowerupCoroutine());
    }

    IEnumerator SpeedPowerupCoroutine()
    {
        currentPowerupDuration += initialPowerupDuration;
        moveSpeed = initialMoveSpeed * speedPowerupMultiplier;

        while (currentPowerupDuration > 0f)
        {
            currentPowerupDuration -= Time.deltaTime;
            yield return null;
        }

        moveSpeed = initialMoveSpeed;
        speedPowerupCoroutine = null;
        currentPowerupDuration = 0f;
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = checkpointPosition;
        _health = maxHealth;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            Respawn();
        }
    }
}
