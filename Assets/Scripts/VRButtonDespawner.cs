using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRButtonDespawner : MonoBehaviour
{
    // Reference to the XR Grab Interactable component
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable grabInteractable;

    // List of GameObjects to despawn/disable
    public GameObject[] objectsToDespawn;

    // Number of objects to despawn (configurable in Inspector)
    public int numberToDespawn = 3;

    void Start()
    {
        // Get the XR Grab Interactable component
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (grabInteractable == null)
        {
            Debug.LogError("XRSimpleInteractable component not found on " + gameObject.name);
            return;
        }

        // Subscribe to the select entered event (when the button is grabbed)
        grabInteractable.selectEntered.AddListener(OnGrab);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        // Ensure numberToDespawn doesn't exceed the array length
        int despawnCount = Mathf.Min(numberToDespawn, objectsToDespawn.Length);

        // Disable/despawn the specified number of GameObjects
        for (int i = 0; i < despawnCount; i++)
        {
            if (objectsToDespawn[i] != null)
            {
                objectsToDespawn[i].SetActive(false); // Disable the GameObject
                // Alternatively, use Destroy(objectsToDespawn[i]); to despawn permanently
            }
        }

        Debug.Log(despawnCount + " objects have been despawned/disabled.");
    }

    void OnDestroy()
    {
        // Unsubscribe from the event to prevent memory leaks
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrab);
        }
    }
}