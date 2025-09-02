using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CanvasController : MonoBehaviour
{
    [Header("References")]
    public GameObject objectToActivate;     // Hidden object to reveal
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable xrButton;   // Your XR Interactable button

    private void Start()
    {
        if (objectToActivate != null)
            objectToActivate.SetActive(false);

        if (xrButton != null)
            xrButton.selectEntered.AddListener(OnXRButtonPressed);
    }

    private void OnDestroy()
    {
        if (xrButton != null)
            xrButton.selectEntered.RemoveListener(OnXRButtonPressed);
    }

    private void OnXRButtonPressed(SelectEnterEventArgs args)
    {
        if (objectToActivate != null)
            objectToActivate.SetActive(true);

        Destroy(gameObject); // 👈 this deletes the Canvas itself
    }
}
