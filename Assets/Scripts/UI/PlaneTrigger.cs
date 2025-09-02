using UnityEngine;

public class PlaneTrigger : MonoBehaviour
{
    public Canvas targetCanvas; // Assign your canvas in the inspector
    public bool hideOnExit = true; // Whether to hide canvas when player exits

    void Start()
    {
        // Ensure the canvas starts disabled if not already
        if (targetCanvas != null)
        {
            targetCanvas.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is the XR Origin (player)
        if (other.CompareTag("Player") || other.gameObject.name.Contains("XR Origin"))
        {
            Debug.Log("Player entered trigger plane");
            
            if (targetCanvas != null)
            {
                targetCanvas.enabled = true;
                Debug.Log("Canvas enabled: " + targetCanvas.name);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Optional: Hide canvas when player leaves the trigger area
        if (hideOnExit && (other.CompareTag("Player") || other.gameObject.name.Contains("XR Origin")))
        {
            Debug.Log("Player exited trigger plane");
            
            if (targetCanvas != null)
            {
                targetCanvas.enabled = false;
                Debug.Log("Canvas disabled: " + targetCanvas.name);
            }
        }
    }
}