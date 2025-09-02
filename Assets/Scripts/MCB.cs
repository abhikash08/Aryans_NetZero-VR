using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.SceneManagement;

public class TriggerInteractable : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;  // Reference to SliderControllerHappy
    [SerializeField] private SliderControllerNetZero nZero;

    private XRSimpleInteractable interactable;
    public GameObject lsource;

    void Start()
    {
        // Get the XR Simple Interactable component
        interactable = GetComponent<XRSimpleInteractable>();

        // Subscribe to the select event (trigger press)
        interactable.selectEntered.AddListener(OnTriggerPressed);
    }

    private void OnTriggerPressed(SelectEnterEventArgs args)
    {
        // Logic when the trigger is pressed
        Destroy(lsource);

        Debug.Log("Trigger pressed on object!");

        // Example: Change object color
        GetComponent<Renderer>().material.color = Color.green;

        // Add your custom logic here, e.g., play a sound, trigger an event
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null) audio.Play();
        happy.SetSliderValue(happy.GetSliderValue() - 15);
        nZero.SetSliderValue(nZero.GetSliderValue() + 19);

            // Call LoadNext after 5 seconds
        Invoke("LoadNext", 5f);
    }
    private void LoadNext()
    {
        // Load the next scene
        SceneManager.LoadScene("City");
    }

    void OnDestroy()
    {
        // Clean up event listener
        interactable.selectEntered.RemoveListener(OnTriggerPressed);
    }
}