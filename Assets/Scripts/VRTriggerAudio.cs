using UnityEngine;

public class VRTriggerAudio : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Get the AudioSource component attached to the sphere
        audioSource = GetComponent<AudioSource>();
        
        // Configure AudioSource for 3D spatial audio
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1.0f; // Set to 3D audio for VR immersion
            audioSource.rolloffMode = AudioRolloffMode.Logarithmic; // Smooth volume falloff
            audioSource.maxDistance = 10f; // Adjust based on your trigger radius
        }
        else
        {
            Debug.LogWarning("No AudioSource found on " + gameObject.name);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is part of the VR player
        if (other.CompareTag("Player") )
        {
            // Play the audio if AudioSource exists and isn't already playing
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.Play();
                Debug.Log("Audio triggered by " + other.gameObject.name);
            }
        }
    }
}