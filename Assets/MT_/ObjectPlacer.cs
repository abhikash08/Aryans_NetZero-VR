using UnityEngine;
using UnityEngine.UI;

public class ObjectPlacer : MonoBehaviour 
{
    [Header("Target Placement Zone")]
    public GameObject targetPlacementZone;  // GameObject with trigger collider
    
    [Header("Placement Settings")]
    public Transform placementPoint;        // Independent empty GameObject where to snap
    
    [Header("UI Settings")]
    public RawImage targetRawImage;         // UI element to change color
    public Color setColor = Color.green;    // Color when placed
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    
    private void OnTriggerEnter(Collider other) 
    {
        if (enableDebugLogs)
            Debug.Log($"ObjectPlacer on {gameObject.name} triggered by: {other.name}");
            
        // Skip if it's the player
        if (other.CompareTag("Player")) return;
        
        // Check if this is our target placement zone
        if (other.gameObject == targetPlacementZone)
        {
            // Snap this object to the independent placement point
            if (placementPoint != null) 
            {
                transform.position = placementPoint.position;
                transform.rotation = placementPoint.rotation;
                
                // Disable gravity when placed
                Rigidbody rb = GetComponent<Rigidbody>();
                if (rb != null)
                {
                    // rb.useGravity = false;
                    rb.isKinematic = true;  // Optional: make it fully static
                }
                
                if (enableDebugLogs)
                    Debug.Log($"Placed {gameObject.name} at {placementPoint.position} - Gravity disabled");
            }
            
            // Change UI color
            if (targetRawImage != null)
            {
                targetRawImage.color = setColor;
                if (enableDebugLogs)
                    Debug.Log($"Changed UI color to {setColor}");
            }
        }
    }
}