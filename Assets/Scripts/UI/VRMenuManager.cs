using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class VRMenuManager : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable;
    
    [Header("Scene Settings")]
    public string sceneToLoad; // Set in inspector: "MT", "CreditsScene", or "Exit"
    
    [Header("Visual Feedback")]
    public GameObject lightSource; // Optional light to destroy on press
    public Color pressedColor = Color.green;
    public Vector3 pressOffset = new Vector3(0, -0.05f, 0); // Button movement on press
    
    [Header("Audio Feedback")]
    public AudioClip pressSound;
    
    private Renderer buttonRenderer;
    private Color originalColor;
    private Vector3 originalPosition;
    private AudioSource audioSource;

    void Start()
    {
        // Get required components
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        buttonRenderer = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
        
        // Store original state
        if (buttonRenderer != null)
            originalColor = buttonRenderer.material.color;
        
        originalPosition = transform.position;

        // Add event listener
        interactable.selectEntered.AddListener(OnButtonPressed);
    }

    private void OnButtonPressed(SelectEnterEventArgs args)
    {
        Debug.Log("Button pressed: " + gameObject.name);

        // Visual feedback - destroy light if assigned
        if (lightSource != null)
            Destroy(lightSource);

        // Visual feedback - change color
        if (buttonRenderer != null)
            buttonRenderer.material.color = pressedColor;

        // Visual feedback - move button
        transform.position = originalPosition + pressOffset;

        // Audio feedback
        if (audioSource != null && pressSound != null)
            audioSource.PlayOneShot(pressSound);

        // Handle different button actions
        Invoke("ExecuteButtonAction", 0.3f); // Short delay for feedback
    }
    
    private void ExecuteButtonAction()
    {
        if (sceneToLoad == "Exit")
        {
            // Quit application
            Debug.Log("Exiting application...");
            Application.Quit();
            
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
        else if (!string.IsNullOrEmpty(sceneToLoad))
        {
            // Load scene
            Debug.Log("Loading scene: " + sceneToLoad);
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("No scene specified for button: " + gameObject.name);
        }
    }

    void OnDestroy()
    {
        // Clean up event listener
        if (interactable != null)
            interactable.selectEntered.RemoveListener(OnButtonPressed);
    }
}