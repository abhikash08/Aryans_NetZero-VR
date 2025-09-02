using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // The name of the scene to load after 15 seconds
    public int x;
    public string sceneToLoad; // Replace with your scene name

    // Start is called before the first frame update
    void Start()
    {
        // Start the scene change after a delay of 15 seconds
        Invoke("ChangeScene", x);
    }

    // This function will be called after 15 seconds
    void ChangeScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
