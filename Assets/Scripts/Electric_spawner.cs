using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Electric_Spawner : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;  // Reference to SliderControllerHappy
    [SerializeField] private SliderControllerNetZero nZero;
    public GameObject[] objectsToPlace; // The 3 objects you place on the plane
    public GameObject hiddenObject;     // The 4th object that will appear when conditions are met

    private int objectsInPlace = 0; // Counter for objects placed correctly

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "REQD")
        {
            objectsInPlace += 1;
        }
    }
    void Update()
    {
        if (objectsInPlace == 3)
        {
            
            ActivateHiddenObject();
            happy.SetSliderValue(happy.GetSliderValue()+10);
            nZero.SetSliderValue(nZero.GetSliderValue()+18);

            // Call LoadNext after 5 seconds
          
        }
    }
    private void LoadNext()
    {
        if ((happy.GetSliderValue() >= 60) && (nZero.GetSliderValue() >= 75))
            SceneManager.LoadScene("Final Happy");
        else if ((happy.GetSliderValue() < 60) && (nZero.GetSliderValue() >= 75))
            SceneManager.LoadScene("Peepoangy");
        else
            SceneManager.LoadScene("PeepoHappyButChudGaye");
    }

    // Activate the hidden object and destroy all others
    private void ActivateHiddenObject()
    {
          Invoke("LoadNext", 5f);
        if (hiddenObject != null && !hiddenObject.activeInHierarchy)
        {
            hiddenObject.SetActive(true); // Enable the hidden object
        }

        // Destroy the other objects on the plane
        foreach (var obj in objectsToPlace)
        {
            Destroy(obj); // Destroy placed objects
        }

        // Optionally, destroy the plane itself if necessary
        gameObject.SetActive(false); // Remove the plane (if required)
    }
}
