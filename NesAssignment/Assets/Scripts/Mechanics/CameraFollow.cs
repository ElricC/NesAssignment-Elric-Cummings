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

    #region Tunable Parameters
    public CameraState currentState = CameraState.Follow;
    public float minXPos = -95.25f;
    public float maxXPos = 95.25f;
    public Transform target;

    [Header("Room Y Positions (Crypt A & Crypt B)")]
    public float upperFloorY = 6.3f;
    public float basementFloorY = -6.3f;
    public float basementThresholdY = -1.0f;
    #endregion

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

    void LateUpdate()
    {
        if (target == null || currentState == CameraState.None) return;
        MoveToPlayer();
    }

    public void MoveToPlayer()
    {
        if (target == null) return;

        float clampedX = Mathf.Clamp(target.position.x, minXPos, maxXPos);
        float targetY = (target.position.y < basementThresholdY) ? basementFloorY : upperFloorY;

        transform.position = new Vector3(clampedX, targetY, transform.position.z);
    }
}