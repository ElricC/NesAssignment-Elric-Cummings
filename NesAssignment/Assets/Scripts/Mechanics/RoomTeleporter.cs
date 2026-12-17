using UnityEngine;

public class RoomTeleporter : MonoBehaviour
{
    [Header("Destination")]
    public Transform targetSpawnPoint;

    [Header("Trigger Mode")]
    [Tooltip("Check this for stairs where the player must press Up or Down. Leave unchecked for doors.")]
    public bool requireVerticalInput = false;
    [Tooltip("-1 for Down (descending stairs), 1 for Up (ascending stairs)")]
    public int requiredDirection = -1;

    private bool playerInZone = false;
    private GameObject player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            player = other.gameObject;

            if (!requireVerticalInput)
            {
                TeleportPlayer();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            player = null;
        }
    }

    private void Update()
    {
        if (requireVerticalInput && playerInZone && player != null)
        {
            float vertical = Input.GetAxisRaw("Vertical");
            if ((requiredDirection < 0 && vertical < 0) || (requiredDirection > 0 && vertical > 0))
            {
                TeleportPlayer();
            }
        }
    }

    private void TeleportPlayer()
    {
        if (targetSpawnPoint != null && player != null)
        {
            player.transform.position = targetSpawnPoint.position;
        }
    }
}