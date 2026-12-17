using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public enum CameraState
    {
        None,
        Follow,
        Bound,
        Transition
    }

    public CameraState currentState = CameraState.Follow;
    public float minXPos = -95.25f;
    public float maxXPos = 95.25f;
    public Transform target;
    public float cameraSpeed = 15f;

    [Header("Room Y Positions (Crypt A vs Crypt B)")]
    public float upperFloorY = 6.3f;
    public float basementFloorY = -6.3f;
    public float basementThresholdY = -1.0f;

    void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }
    }

    public void MoveToPlayer()
    {
        if (target == null) return;

        float clampedX = Mathf.Clamp(target.position.x, minXPos, maxXPos);
        float targetY = (target.position.y < basementThresholdY) ? basementFloorY : upperFloorY;

        transform.position = new Vector3(clampedX, targetY, transform.position.z);
    }

    void LateUpdate()
    {
        if (target == null || currentState == CameraState.None)
        {
            return;
        }

        Vector3 targetPos = transform.position;
        targetPos.x = Mathf.Clamp(target.position.x, minXPos, maxXPos);
        targetPos.y = (target.position.y < basementThresholdY) ? basementFloorY : upperFloorY;

        // Snap Y instantly when Simon teleports between Crypt A and Crypt B so he never goes off-screen
        if (Mathf.Abs(transform.position.y - targetPos.y) > 2f)
        {
            transform.position = new Vector3(targetPos.x, targetPos.y, transform.position.z);
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            cameraSpeed * Time.deltaTime
        );
    }
}