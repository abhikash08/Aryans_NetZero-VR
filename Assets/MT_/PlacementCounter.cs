using UnityEngine;
using UnityEngine.UI;  // For accessing UI Image components
using UnityEngine.SceneManagement;

public class PlacementCounter : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;  // Reference to SliderControllerHappy
    [SerializeField] private SliderControllerNetZero nZero;
    [Tooltip("How many objects must be placed before Stage3Object appears")]
    public int requiredPlacements = 3;

    [Header("References")]
    public GameObject stage3Object; // Fourth object, inactive at start

    private int currentPlacements = 0;

    private void Start()
    {
        if (stage3Object != null)
            stage3Object.SetActive(false); // ensure inactive
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the placed object has the right tag
        if (other.CompareTag("Leaf"))
        {
            // Destroy the placed object
            Destroy(other.gameObject);

            // Count placement
            currentPlacements++;
            Debug.Log($"Placed {currentPlacements}/{requiredPlacements}");

            // If enough objects placed, activate Stage3Object
            if (currentPlacements >= requiredPlacements && stage3Object != null)
            {
                stage3Object.SetActive(true);
                happy.SetSliderValue(80);
                nZero.SetSliderValue(33);
                // Call LoadNext after 10 seconds
                Invoke("LoadNext", 5f);
            }
        }
    }
    private void LoadNext()
    {
        SceneManager.LoadScene("OxidationPond");
    }
}
