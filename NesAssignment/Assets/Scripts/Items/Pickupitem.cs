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

    #region Tunable Parameters
    [Header("Pickup Item Settings")]
    public ItemType itemType = ItemType.Score;
    public int amount = 100;
    #endregion

    void Start()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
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

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.pickupSFX);

        Destroy(gameObject);
    }
}