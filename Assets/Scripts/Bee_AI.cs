using UnityEngine;

public class BeeChaser : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f; // Speed of movement toward target
    public float rotationSpeed = 10f; // Rotation speed for alignment
    public float heightOffset = 1f; // Y offset above XR Origin
    public float distanceOffset = 2f; // Offset in front of the XR Origin (forward direction)
    public float destroyRadius = 0.5f; // Radius for destruction (XR Origin or swatter)

    private Transform xrOrigin; // Reference to XR Origin

    void Start()
    {
        // Find the XR Origin by tag
        xrOrigin = GameObject.FindGameObjectWithTag("XR Origin").transform;

        if (xrOrigin == null)
        {
            Debug.LogError($"[{gameObject.name}] XR Origin not found! Make sure the object has the 'XR Origin' tag.");
        }
        else
        {
            Debug.Log($"[{gameObject.name}] XR Origin found at position: {xrOrigin.position}");
        }
    }

    void Update()
    {
        if (xrOrigin == null) return;

        // Calculate target position based on the XR Origin's position and forward direction
        Vector3 targetPosition = xrOrigin.position + xrOrigin.forward * distanceOffset + Vector3.up * heightOffset;

        // Move directly toward target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        // Calculate direction to target position
        Vector3 direction = (targetPosition - transform.position).normalized;

        // Rotate towards target position
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        // Check distance to XR Origin for destruction
        float distanceToOrigin = Vector3.Distance(transform.position, xrOrigin.position);
        if (distanceToOrigin <= destroyRadius)
        {
            Debug.Log($"[{gameObject.name}] Destroying bee within radius {destroyRadius} of XR Origin at position: {transform.position}, XR Origin position: {xrOrigin.position}, distance: {distanceToOrigin:F2}");
            Destroy(gameObject);
            return;
        }

        // Check distance to swatter objects
        GameObject[] swatters = GameObject.FindGameObjectsWithTag("Swat");
        foreach (GameObject swatter in swatters)
        {
            float distanceToSwatter = Vector3.Distance(transform.position, swatter.transform.position);
            if (distanceToSwatter <= destroyRadius)
            {
                Debug.Log($"[{gameObject.name}] Destroying bee within radius {destroyRadius} of swatter '{swatter.name}' at position: {transform.position}, swatter position: {swatter.transform.position}, distance: {distanceToSwatter:F2}");
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(ScoreManager.Instance.scorePerBee);
                }
                else
                {
                    Debug.LogWarning($"[{gameObject.name}] ScoreManager instance not found! Score not incremented.");
                }
                Destroy(gameObject);
                return;
            }
        }

        // Log movement details
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
        Debug.Log($"[{gameObject.name}] Moving to target position: {targetPosition}, current position: {transform.position}, XR Origin position: {xrOrigin.position}, distance to target: {distanceToTarget:F2}, distance to XR Origin: {distanceToOrigin:F2}");
    }

    // Visualize the target position and destroy radius in scene view
    void OnDrawGizmosSelected()
    {
        if (xrOrigin != null)
        {
            // Draw target position
            Gizmos.color = Color.yellow;
            Vector3 targetPos = xrOrigin.position + xrOrigin.forward * distanceOffset + Vector3.up * heightOffset;
            Gizmos.DrawWireSphere(targetPos, 0.3f);
            Gizmos.DrawLine(transform.position, targetPos);

            // Draw destroy radius around XR Origin
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(xrOrigin.position, destroyRadius);

            // Draw destroy radius around swatters
            GameObject[] swatters = GameObject.FindGameObjectsWithTag("Swat");
            foreach (GameObject swatter in swatters)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(swatter.transform.position, destroyRadius);
            }
        }
    }
}
