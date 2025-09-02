using UnityEngine;

public class TriggerUI : MonoBehaviour 
{
    [Tooltip("Canvas to enable/disable")]
    public GameObject targetCanvas;
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    
    private void Start() 
    {
        if (targetCanvas != null)
            targetCanvas.SetActive(false);   // disabled at start
    }
    
    private void OnTriggerEnter(Collider other) 
    {
        if (enableDebugLogs)
            Debug.Log($"TriggerUI Enter: {other.name} with tag: {other.tag}");
            
        if (other.CompareTag("Player"))
        {
            if (targetCanvas != null)
            {
                targetCanvas.SetActive(true);
                if (enableDebugLogs)
                    Debug.Log($"Enabled canvas: {targetCanvas.name}");
            }
        }
    }
    
    private void OnTriggerExit(Collider other) 
    {
        if (enableDebugLogs)
            Debug.Log($"TriggerUI Exit: {other.name} with tag: {other.tag}");
            
        if (other.CompareTag("Player"))
        {
            if (targetCanvas != null)
            {
                targetCanvas.SetActive(false);
                if (enableDebugLogs)
                    Debug.Log($"Disabled canvas: {targetCanvas.name}");
            }
        }
    }
}
