using UnityEngine;
using UnityEngine.SceneManagement;

public class cutscene1 : MonoBehaviour
{
    public AudioSource speaker1AudioSource;  // First speaker's AudioSource
    public AudioSource speaker2AudioSource;
    public AudioSource speaker3AudioSource;  // Third speaker's AudioSource
    public AudioClip speaker1Clip;           // Audio clip for speaker 1
    public AudioClip speaker2Clip;
    public AudioClip speaker3Clip;          // Audio clip for speaker 3

    void Start()
    {
        // Start by playing speaker 1's audio
        PlaySpeaker1();
    }

    void PlaySpeaker1()
    {
        speaker1AudioSource.clip = speaker1Clip;
        speaker1AudioSource.Play();

        // After speaker 1's audio finishes, play speaker 2's audio
        Invoke("PlaySpeaker2", speaker1AudioSource.clip.length);
    }

    void PlaySpeaker2()
    {
        speaker2AudioSource.clip = speaker2Clip;
        speaker2AudioSource.Play();

        // After speaker 2's audio finishes, play speaker 3's audio
        Invoke("PlaySpeaker3", speaker2AudioSource.clip.length);
    }

    void PlaySpeaker3()
    {
        speaker3AudioSource.clip = speaker3Clip;
        speaker3AudioSource.Play();

        // After speaker 3's audio finishes, load the Tutorial scene
        Invoke("LoadTutorialScene", speaker3AudioSource.clip.length + 1.0f);
    }

    void LoadTutorialScene()
    {
        SceneManager.LoadScene("Tutorial");
    }
}
