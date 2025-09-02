using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRButtonDeSpawn : MonoBehaviour
{
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable simpleInteractable;

    [Header("Objects to Activate")]
    public GameObject[] objectsToActivate;

    void Start()
    {
        // Get the XR Simple Interactable component
        simpleInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (simpleInteractable == null)
        {
            Debug.LogError("XRSimpleInteractable component not found on " + gameObject.name);
            return;
        }

        // Subscribe to the selectEntered event (when button is pressed/activated)
        simpleInteractable.selectEntered.AddListener(OnButtonPressed);
    }

    private void OnButtonPressed(SelectEnterEventArgs args)
    {
        foreach (GameObject obj in objectsToActivate)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        Debug.Log(objectsToActivate.Length + " objects have been activated.");
    }

    void OnDestroy()
    {
        if (simpleInteractable != null)
        {
            simpleInteractable.selectEntered.RemoveListener(OnButtonPressed);
        }
    }
}
