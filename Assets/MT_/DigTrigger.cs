using UnityEngine;

public class DigTrigger : MonoBehaviour
{
    [Header("References")]
    public GameObject canvasToToggle;   // Assign your Canvas here

    private void Start()
    {
        if (canvasToToggle != null)
            canvasToToggle.SetActive(false); // hide at start
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && canvasToToggle != null)
        {
            canvasToToggle.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && canvasToToggle != null)
        {
            canvasToToggle.SetActive(false);
        }
    }
}
