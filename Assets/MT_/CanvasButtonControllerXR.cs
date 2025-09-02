using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CanvasButtonControllerXR : MonoBehaviour
{
    [Header("References")]
    public GameObject firstGameObject;   // The trigger region
    public GameObject currentCanvas;     // This canvas
    public GameObject nextCanvas;        // Next canvas to enable

    [Header("XR Button")]
    public XRSimpleInteractable xrButton;  // Specifically for XRSimpleInteractable

    [Header("Audio Settings")]
    public AudioClip canvasAppearSound;   // The sound to play when the canvas appears
    private AudioSource audioSource;      // AudioSource component to play the sound

    [Header("Debug")]
    public bool enableDebugLogs = true;

    private void Start()
    {
        if (nextCanvas != null)
            nextCanvas.SetActive(false);   // disable second canvas at start

        // Auto-find XR button if not assigned
        if (xrButton == null)
            xrButton = GetComponent<XRSimpleInteractable>();

        // Initialize AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>(); // Add AudioSource if not attached
            if (enableDebugLogs)
                Debug.Log($"Added AudioSource component to {gameObject.name}");
        }

        if (enableDebugLogs)
        {
            if (xrButton == null)
                Debug.LogError($"No XRSimpleInteractable found on {gameObject.name}");
            else
                Debug.Log($"XRSimpleInteractable found and assigned on {gameObject.name}");
        }
    }

    private void OnEnable()
    {
        if (xrButton != null)
        {
            // Use selectEntered instead of activated for XRSimpleInteractable
            xrButton.selectEntered.AddListener(OnButtonPressed);

            // Alternative: you can also try activated if that's what you want
            // xrButton.activated.AddListener(OnButtonActivated);

            if (enableDebugLogs)
                Debug.Log($"Button listener added for {gameObject.name}");
        }
    }

    private void OnDisable()
    {
        if (xrButton != null)
        {
            xrButton.selectEntered.RemoveListener(OnButtonPressed);
            // xrButton.activated.RemoveListener(OnButtonActivated);
        }
    }

    private void OnButtonPressed(SelectEnterEventArgs args)
    {
        if (enableDebugLogs)
            Debug.Log($"Button pressed on {gameObject.name} by {args.interactorObject.transform.name}");

        ExecuteButtonAction();
    }

    // Alternative method if you prefer using activated
    private void OnButtonActivated(ActivateEventArgs args)
    {
        if (enableDebugLogs)
            Debug.Log($"Button activated on {gameObject.name}");

        ExecuteButtonAction();
    }

    private void ExecuteButtonAction()
    {
        if (firstGameObject != null)
        {
            firstGameObject.SetActive(false);
            if (enableDebugLogs)
                Debug.Log($"Disabled first GameObject: {firstGameObject.name}");
        }

        if (currentCanvas != null)
        {
            currentCanvas.SetActive(false);
            if (enableDebugLogs)
                Debug.Log($"Disabled current canvas: {currentCanvas.name}");
        }

        if (nextCanvas != null)
        {
            nextCanvas.SetActive(true);
            if (enableDebugLogs)
                Debug.Log($"Enabled next canvas: {nextCanvas.name}");

            // Play sound when the next canvas appears
            if (canvasAppearSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(canvasAppearSound);  // Play the sound once
                if (enableDebugLogs)
                    Debug.Log("Playing canvas appear sound.");
            }
        }
    }
}
