using UnityEngine;

public class RegionTrigger : MonoBehaviour
{
    [Header("References")]
    public GameObject canvasToToggle; // Assign your Canvas here

    private void Start()
    {
        if (canvasToToggle != null)
            canvasToToggle.SetActive(false); // Ensure off at start
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canvasToToggle != null)
                canvasToToggle.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canvasToToggle != null)
                canvasToToggle.SetActive(false);
        }
    }
}
