using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class audio_manager : MonoBehaviour
{
    [System.Serializable]
    public class AudioGroup
    {
        public AudioSource audioSource;       // The source that plays the clips
        public List<AudioClip> audioClips;    // Clips to be played in order
    }

    [Header("Audio Settings")]
    public List<AudioGroup> audioGroups;      // Collection of audio groups
    public bool playOnStart = true;           // Should it start automatically?

    [Header("Scene Settings")]
    public string sceneToLoad;                // Scene name to load after all audio finishes
    public float delayBeforeLoad = 1f;        // Delay before loading the scene after last audio

    private void Start()
    {
        if (playOnStart)
        {
            StartCoroutine(PlayAllAudioThenLoadScene());
        }
    }

    public void PlayAndLoadScene()
    {
        StartCoroutine(PlayAllAudioThenLoadScene());
    }

    private IEnumerator PlayAllAudioThenLoadScene()
    {
        foreach (var group in audioGroups)
        {
            if (group.audioSource != null && group.audioClips.Count > 0)
            {
                foreach (var clip in group.audioClips)
                {
                    group.audioSource.clip = clip;
                    group.audioSource.Play();
                    yield return new WaitForSeconds(clip.length);
                }
            }
        }

        // Wait before loading
        yield return new WaitForSeconds(delayBeforeLoad);

        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
