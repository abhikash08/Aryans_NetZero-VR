using UnityEngine;

public class Dig : MonoBehaviour
{
    [Tooltip("How many hits before the Pit is destroyed")]
    public int hitsToDestroy = 3;

    [Header("Next Stage Object")]
    public GameObject objectToActivate;  // Stage2 object (inactive at start)

    private void OnCollisionEnter(Collision collision)
    {
        // Only count collisions with Pit's NON-trigger colliders
        if (collision.gameObject.CompareTag("Pit") && !collision.collider.isTrigger)
        {
            // Check if the Pit already has a hit tracker
            HitCounter counter = collision.gameObject.GetComponent<HitCounter>();
            if (counter == null)
            {
                counter = collision.gameObject.AddComponent<HitCounter>();
            }

            // Increase hit count
            counter.hitCount++;

            Debug.Log($"{collision.gameObject.name} was hit {counter.hitCount} times.");

            // Destroy pit if reached limit
            if (counter.hitCount >= hitsToDestroy)
            {
                Destroy(collision.gameObject);

                // Disable the digger (this object)
                gameObject.SetActive(false);

                // Activate Stage2 object
                if (objectToActivate != null)
                    objectToActivate.SetActive(true);
            }
        }
    }
}

// Helper class to track hits per Pit object
public class HitCounter : MonoBehaviour
{
    public int hitCount = 0;
}
