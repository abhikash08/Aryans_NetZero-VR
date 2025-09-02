using UnityEngine;
using UnityEngine.UI;  // For accessing UI Image components
using UnityEngine.SceneManagement;

public class Car_dialogue : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;  // Reference to SliderControllerHappy
    [SerializeField] private SliderControllerNetZero nZero;
    public GameObject chudgye;
    public GameObject reference;
    public GameObject gadi;
    public GameObject banda;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Cycle")
        {
            chudgye.SetActive(true);
            Destroy(banda);
            reference.SetActive(true);
            Destroy(collision.gameObject);
            happy.SetSliderValue(happy.GetSliderValue() - 15);
            nZero.SetSliderValue(nZero.GetSliderValue() + 20);


            // Call LoadNext after 5 seconds
            Invoke("LoadNext", 5f);
            gadi.SetActive(false);
        }
        if (collision.gameObject.tag == "Ticket")
        {
            Destroy(collision.gameObject);
            Destroy(banda);
            happy.SetSliderValue(happy.GetSliderValue() - 10);
            nZero.SetSliderValue(nZero.GetSliderValue() + 10);

            // Call LoadNext after 5 seconds
            Invoke("LoadNext", 5f);
            gadi.SetActive(false);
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
}
