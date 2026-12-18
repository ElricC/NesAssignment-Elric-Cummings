using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class StageGoal : MonoBehaviour
{
    #region Tunable Parameters
    public float bobSpeed = 3f;
    public float bobHeight = 0.15f;
    #endregion

    #region Properties & State
    private Vector3 startPos;
    #endregion

    void Start()
    {
        startPos = transform.position;
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerStageClear();
            }
        }
    }
}
