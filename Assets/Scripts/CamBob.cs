using UnityEngine;

public class VRCameraBob : MonoBehaviour
{
    [Header("Bob Settings")]
    public float bobFrequency = 1.5f;
    public float bobAmplitude = 0.05f;
    public float bobSmoothness = 5f;

    [Header("Movement Detection")]
    public float movementThreshold = 0.1f;

    private Vector3 originalPosition;
    private float bobTimer;
    private Vector3 previousPosition;
    private bool isMoving;

    void Start()
    {
        // Store original local position
        originalPosition = transform.localPosition;
        previousPosition = transform.parent.position;
    }

    void Update()
    {
        CheckMovement();
        ApplyBobEffect();
        UpdatePreviousPosition();
    }

    void CheckMovement()
    {
        // Calculate movement speed based on parent (player) movement
        Vector3 currentPosition = transform.parent.position;
        float movementSpeed = Vector3.Distance(previousPosition, currentPosition) / Time.deltaTime;
        
        isMoving = movementSpeed > movementThreshold;
    }

    void ApplyBobEffect()
    {
        if (isMoving)
        {
            // Update bob timer
            bobTimer += Time.deltaTime * bobFrequency;
            
            // Calculate bob offset (vertical movement only for VR comfort)
            float bobOffset = Mathf.Sin(bobTimer) * bobAmplitude;
            
            // Apply smooth bob effect
            Vector3 targetPosition = originalPosition + new Vector3(0, bobOffset, 0);
            transform.localPosition = Vector3.Lerp(
                transform.localPosition, 
                targetPosition, 
                bobSmoothness * Time.deltaTime
            );
        }
        else
        {
            // Smoothly return to original position
            bobTimer = 0f;
            transform.localPosition = Vector3.Lerp(
                transform.localPosition, 
                originalPosition, 
                bobSmoothness * Time.deltaTime
            );
        }
    }

    void UpdatePreviousPosition()
    {
        previousPosition = transform.parent.position;
    }

    // Optional: Adjust parameters at runtime
    public void SetBobParameters(float frequency, float amplitude, float smoothness)
    {
        bobFrequency = Mathf.Max(0.1f, frequency);
        bobAmplitude = Mathf.Max(0f, amplitude);
        bobSmoothness = Mathf.Max(0.1f, smoothness);
    }
}