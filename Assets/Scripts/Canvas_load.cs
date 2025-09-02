using UnityEngine;

public class Canvas_load : MonoBehaviour
{
    [Header("References")]
    public AudioSource audioSource;        // The AudioSource that plays the clip
    public GameObject objectToShow;        // The object to appear

    void Start()
    {
        if (objectToShow != null)
            objectToShow.SetActive(false); // Hide the object at start

        if (audioSource != null && audioSource.clip != null)
        {
            // Start coroutine to wait for audio to finish
            StartCoroutine(WaitForAudio());
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is missing!");
        }
    }

    private System.Collections.IEnumerator WaitForAudio()
    {
        // Play the audio
        audioSource.Play();

        // Wait until it finishes
        yield return new WaitForSeconds(audioSource.clip.length);

        // Show the object
        objectToShow.SetActive(true);
    }
}
