using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
public class Panel_snap : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;  // Reference to SliderControllerHappy
    [SerializeField] private SliderControllerNetZero nZero;
    public GameObject refer;
    private Transform pos;
    void Start()
    {
        pos = refer.GetComponent<Transform>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Panel")
        {
            collision.gameObject.transform.position = pos.position;
            collision.gameObject.transform.rotation = pos.rotation;
            collision.gameObject.transform.localScale = pos.localScale;
            happy.SetSliderValue(happy.GetSliderValue() - 5);
            nZero.SetSliderValue(nZero.GetSliderValue() + 1);

            // Call LoadNext after 5 seconds
            Invoke("LoadNext", 5f);

        }
    }
    private void LoadNext()
    {
        // Load the next scene
        SceneManager.LoadScene("City");
    }
}