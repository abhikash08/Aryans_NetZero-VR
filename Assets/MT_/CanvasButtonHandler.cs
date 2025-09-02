using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.SceneManagement;

public class CanvasButtonHandler : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;
    [SerializeField] private SliderControllerNetZero nZero;

    [Header("References")]
    public GameObject regionObject;   // The GameObject with Box Collider
    public GameObject canvasObject;   // The Canvas itself
    public XRSimpleInteractable button; // XR Simple Interactable button

    private void Start()
    {
        if (button != null)
        {
            // Subscribe to "select" event (button pressed)
            button.selectEntered.AddListener(OnXRButtonPressed);
            Debug.Log("Button listener added successfully");
        }
        else
        {
            Debug.LogError("Button reference is null! Please assign the button in the inspector.");
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.selectEntered.RemoveListener(OnXRButtonPressed);
        }
    }

    /// <summary>
    /// Called when the XR button is pressed.
    /// </summary>
    private void OnXRButtonPressed(SelectEnterEventArgs args)
    {
        Debug.Log("XR Button Pressed!");

        if (regionObject != null)
        {
            regionObject.SetActive(false);
            Debug.Log("Region object deactivated");
        }

        if (canvasObject != null)
        {
            canvasObject.SetActive(false);
            Debug.Log("Canvas object deactivated");
            happy.SetSliderValue(75);
            nZero.SetSliderValue(40);
            // Call LoadNext after 10 seconds
            Invoke("LoadNext", 5f);
        }
    }

    // Method to load the next scene
    private void LoadNext()
    {
        SceneManager.LoadScene("OxidationPond");
    }

    // Optional: Add this method to test button functionality
    [ContextMenu("Test Button Press")]
    public void TestButtonPress()
    {
        OnXRButtonPressed(null);
    }
}
