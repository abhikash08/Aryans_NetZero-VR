using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MultiCanvasButtonHandler : MonoBehaviour
{
    [Header("References")]
    public GameObject thisCanvas;        // This canvas
    public XRSimpleInteractable button;  // XR button on this canvas

    [Header("Other Canvases")]
    public GameObject[] otherCanvases;   // Drag the other two canvases here

    private void Start()
    {
        if (button != null)
        {
            button.selectEntered.AddListener(OnXRButtonPressed);
            Debug.Log("Button listener added for " + thisCanvas.name);
        }
        else
        {
            Debug.LogError("Button reference is null on " + gameObject.name);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.selectEntered.RemoveListener(OnXRButtonPressed);
        }
    }

    private void OnXRButtonPressed(SelectEnterEventArgs args)
    {
        Debug.Log("Button pressed on " + thisCanvas.name);

        // Only delete the other canvases, not this one
        foreach (var otherCanvas in otherCanvases)
        {
            if (otherCanvas != null)
            {
                Destroy(otherCanvas); // Permanently deletes them
                Debug.Log("Deleted: " + otherCanvas.name);
            }
        }
    }
}