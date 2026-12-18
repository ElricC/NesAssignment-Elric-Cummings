using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    #region Component References
    private Rigidbody2D rb;
    private BoxCollider2D bc;
    private SpriteRenderer sr;
    private Animator anim;
    private float walkAnimTimer = 0f;
    #endregion

    #region Tunable Parameters
    [Header("Movement & Jump")]
    public float moveSpeed = 6.0f;
    public float jumpForce = 12.0f;
    public float normalGravityScale = 3.0f;
    public LayerMask groundLayer;

    [Header("Whip")]
    public GameObject whipHitbox;
    public float whipActiveDelay = 0.20f;
    public float whipActiveDuration = 0.20f;

    [Header("Stats & Invulnerability")]
    public int maxHealth = 10;
    public int health = 10;
    public int score = 0;
    public float invulnerableDuration = 1.0f;
    #endregion

    #region Properties & State
    private bool isGrounded = false;
    private bool isAttacking = false;
    private bool isInvulnerable = false;
    private Coroutine whipCoroutine;
    #endregion

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        rb.freezeRotation = true;
        rb.gravityScale = normalGravityScale;
        health = maxHealth;

        if (whipHitbox != null)
        {
            whipHitbox.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        CheckGround();

        float moveX = Input.GetAxisRaw("Horizontal");
        bool jumpPressed = Input.GetButtonDown("Jump");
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
            rb.gravityScale = normalGravityScale;
        }

        if (isAttacking && isGrounded)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

            if (!isAttacking)
            {
                if (moveX < 0f)
                {
                    transform.localScale = new Vector3(1f, 1f, 1f);
                }
                else if (moveX > 0f)
                {
                    transform.localScale = new Vector3(-1f, 1f, 1f);
                }
            }
        }

        if (jumpPressed && isGrounded && !isAttacking)
        {
            rb.gravityScale = normalGravityScale;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (fireInput && !isAttacking)
        {
            if (whipCoroutine != null) StopCoroutine(whipCoroutine);
            whipCoroutine = StartCoroutine(WhipAttackCoroutine());
        }

        if (Mathf.Abs(moveX) > 0.01f)
        {
            walkAnimTimer = 0.12f;
        }
        else if (walkAnimTimer > 0f)
        {
            walkAnimTimer -= Time.deltaTime;
        }

        float walkSpeed = (Mathf.Abs(moveX) > 0.01f || walkAnimTimer > 0f) ? 1f : 0f;

        anim.SetBool("isGrounded", isGrounded);
        anim.SetBool("isAttacking", isAttacking);
        anim.SetFloat("moveX", walkSpeed);
    }

    void CheckGround()
    {
        Vector2 footPosition = new Vector2(bc.bounds.center.x, bc.bounds.min.y);
        Vector2 footBoxSize = new Vector2(bc.bounds.size.x * 0.85f, 0.15f);
        isGrounded = Physics2D.OverlapBox(footPosition, footBoxSize, 0f, groundLayer);
    }

    IEnumerator WhipAttackCoroutine()
    {
        isAttacking = true;
        anim.SetTrigger("attack");
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.whipSFX);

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

        health = Mathf.Clamp(health - damage, 0, maxHealth);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.playerHurtSFX);
        if (GameManager.Instance != null) GameManager.Instance.UpdateHUD();

        if (health <= 0)
        {
            if (GameManager.Instance != null) GameManager.Instance.OnPlayerDeath();
            return;
        }

        StartCoroutine(InvulnerabilityFlash());
    }

    public void Heal(int amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth);
        if (GameManager.Instance != null) GameManager.Instance.UpdateHUD();
    }

    public void SpeedPowerup()
    {
        StartCoroutine(SpeedBoostCoroutine());
    }

    IEnumerator SpeedBoostCoroutine()
    {
        float originalSpeed = moveSpeed;
        moveSpeed *= 1.4f;
        yield return new WaitForSeconds(8.0f);
        moveSpeed = originalSpeed;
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            if (GameManager.Instance != null) GameManager.Instance.OnPlayerDeath();
        }
    }
}