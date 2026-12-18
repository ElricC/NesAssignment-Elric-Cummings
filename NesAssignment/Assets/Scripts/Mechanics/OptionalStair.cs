using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EdgeCollider2D))]
public class OptionalStair : MonoBehaviour
{
    #region Component References
    private EdgeCollider2D stairCollider;
    private Transform player;
    private Collider2D playerCollider;
    #endregion

    #region Properties & State
    private Bounds activeBounds;
    private Bounds exitBounds;
    private bool isDropping = false;
    #endregion

    void Start()
    {
        stairCollider = GetComponent<EdgeCollider2D>();

        activeBounds = stairCollider.bounds;
        activeBounds.Expand(new Vector3(2.0f, 2.5f, 0f));

        exitBounds = stairCollider.bounds;
        exitBounds.Expand(new Vector3(3.0f, 3.5f, 0f));

        stairCollider.enabled = false;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerCollider = playerObj.GetComponent<Collider2D>();
        }
    }

    void Update()
    {
        if (player == null || playerCollider == null) return;

        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 footPos = new Vector3(playerCollider.bounds.center.x, playerCollider.bounds.min.y, 0f);

        if (vertical > 0 && activeBounds.Contains(footPos))
        {
            stairCollider.enabled = true;
        }
        else if (vertical < 0 && activeBounds.Contains(footPos))
        {
            stairCollider.enabled = true;
            if (!isDropping) StartCoroutine(DropThroughTopPlatform());
        }
        else if (!exitBounds.Contains(footPos))
        {
            stairCollider.enabled = false;
        }
    }

    IEnumerator DropThroughTopPlatform()
    {
        isDropping = true;

        Vector2 footCheckPos = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y);
        Vector2 footCheckSize = new Vector2(playerCollider.bounds.size.x * 1.2f, 0.5f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(footCheckPos, footCheckSize, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<PlatformEffector2D>() != null && hit != stairCollider)
            {
                Physics2D.IgnoreCollision(playerCollider, hit, true);
                yield return new WaitForSeconds(0.4f);
                Physics2D.IgnoreCollision(playerCollider, hit, false);
                break;
            }
        }

        isDropping = false;
    }
}