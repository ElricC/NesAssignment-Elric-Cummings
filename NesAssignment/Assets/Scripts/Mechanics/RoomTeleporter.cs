using UnityEngine;

public class RoomTeleporter : MonoBehaviour
{
    #region Tunable Parameters
    [Header("Destination")]
    public Transform targetSpawnPoint;

    [Header("Trigger Mode")]
    public bool requireVerticalInput = false;
    public int requiredDirection = -1;
    #endregion

    #region Properties & State
    private bool playerInZone = false;
    private GameObject player;
    #endregion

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