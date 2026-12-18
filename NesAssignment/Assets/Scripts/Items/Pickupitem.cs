using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class PickupItem : MonoBehaviour
{
    public enum ItemType
    {
        Score,
        Health,
        SpeedBoost
    }

    [Header("Pickup Settings")]
    public ItemType itemType = ItemType.Score;
    public int amount = 100; 

    [Header("Optional Bobbing Effect")]
    public bool bobInPlace = true;
    public float bobSpeed = 3f;
    public float bobHeight = 0.12f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void Update()
    {
        if (bobInPlace)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(startPos.x, newY, startPos.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        PlayerController player = collision.GetComponent<PlayerController>();
        if (player == null) return;

        switch (itemType)
        {
            case ItemType.Score:
                if (GameManager.Instance != null) GameManager.Instance.AddScore(amount);
                else player.score += amount;
                break;

            case ItemType.Health:
                player.Heal(amount);
                break;

            case ItemType.SpeedBoost:
                player.SpeedPowerup();
                break;
        }

        Destroy(gameObject);
    }
}