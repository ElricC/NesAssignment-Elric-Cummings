using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class CandleContainer : MonoBehaviour
{
    [Tooltip("Drag one of your Pickup prefabs here")]
    public GameObject itemToDrop;

    void Start()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Whip"))
        {
            if (itemToDrop != null)
            {
                Instantiate(itemToDrop, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
