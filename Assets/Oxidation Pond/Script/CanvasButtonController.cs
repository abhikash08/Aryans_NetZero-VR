using UnityEngine;

using UnityEngine.SceneManagement;
using System.Collections;

public class CanvasButtonController : MonoBehaviour
{
    [SerializeField] private SliderControllerHappy happy;
    [SerializeField] private SliderControllerNetZero nZero;
    [Header("VR Interactable Objects")]
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable button1Interactable;
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable button2Interactable;

    [Header("UI References")]
    public Canvas targetCanvas1;
    public Canvas targetCanvas2;

    [Header("Game Objects to Enable")]
    public GameObject gameObject1;
    public GameObject gameObject2;

    [Header("Scene Restart Settings")]
    public float timeoutDuration = 10f;

    private Coroutine timeoutCoroutine;
    private bool buttonClicked = false;

    void Start()
    {
        if (button1Interactable != null)
            button1Interactable.selectEntered.AddListener((args) => OnVRButtonClicked(gameObject1, targetCanvas1, 1, happy.GetSliderValue()+2, nZero.GetSliderValue()+2.5f));

        if (button2Interactable != null)
            button2Interactable.selectEntered.AddListener((args) => OnVRButtonClicked(gameObject2, targetCanvas2, 2, happy.GetSliderValue()+0, nZero.GetSliderValue()+7.5f));
    }

    void OnEnable()
    {
        StartTimeoutTimer();
    }

    void OnDisable()
    {
        StopTimeoutTimer();
    }

    void StartTimeoutTimer()
    {
        buttonClicked = false;
        StopTimeoutTimer();
        timeoutCoroutine = StartCoroutine(TimeoutCountdown());
    }

    void StopTimeoutTimer()
    {
        if (timeoutCoroutine != null)
            StopCoroutine(timeoutCoroutine);
    }

    IEnumerator TimeoutCountdown()
    {
        yield return new WaitForSeconds(timeoutDuration);
        if (!buttonClicked)
            RestartScene();
    }

    void OnVRButtonClicked(GameObject objectToEnable, Canvas canvasToHide, int buttonNumber, float hapy, float nz)
    {
        buttonClicked = true;
        StopTimeoutTimer();

        if (objectToEnable != null)
            objectToEnable.SetActive(true);

        StartCoroutine(HideCanvasAfterDelay(0.5f, canvasToHide));
        happy.SetSliderValue(hapy);
        nZero.SetSliderValue(nz);
            // Call LoadNext after 10 seconds
        Invoke("LoadNext", 5f);
    }
    private void LoadNext()
    {
        SceneManager.LoadScene("Lower OAT");
    }

    IEnumerator HideCanvasAfterDelay(float delay, Canvas canvasToHide)
    {
        yield return new WaitForSeconds(delay);
        if (canvasToHide != null)
            canvasToHide.gameObject.SetActive(false);
    }

    void RestartScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
