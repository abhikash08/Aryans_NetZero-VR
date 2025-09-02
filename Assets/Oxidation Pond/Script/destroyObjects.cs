using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class destroyObjects : MonoBehaviour 
{
    [SerializeField] private SliderControllerHappy happy;
    [SerializeField] private SliderControllerNetZero nZero;
    [Header("Destruction Counter")]
    public int destructionCount = 0;
    public int targetCount = 1;
    
    [Header("Reward Canvas Options")]
    [Tooltip("Choose reward method: Single Canvas or Dual Canvas")]
    public RewardMethod rewardMethod = RewardMethod.SingleCanvas;
    
    [Header("Single Canvas Setup")]
    public Canvas rewardCanvas;
    public float canvasDisplayTime = 10f;
    
    [Header("Dual Canvas Setup")]
    public Canvas rewardCanvas1;
    public Canvas rewardCanvas2;
    
    [Header("Canvas Behavior")]
    [Tooltip("For dual canvas: show both at once or one at a time")]
    public DualCanvasBehavior dualBehavior = DualCanvasBehavior.ShowBoth;
    
    public enum RewardMethod { SingleCanvas, DualCanvas }
    public enum DualCanvasBehavior { ShowBoth, ShowAlternating, ShowRandom }
    
    private HashSet<GameObject> objectsBeingDestroyed = new HashSet<GameObject>();
    private bool showCanvas1Next = true;

    // 🔹 Make sure canvases are OFF immediately when scene loads
    void Awake()
    {
        if (rewardMethod == RewardMethod.SingleCanvas)
        {
            if (rewardCanvas != null)
                rewardCanvas.gameObject.SetActive(false);
        }
        else
        {
            if (rewardCanvas1 != null)
                rewardCanvas1.gameObject.SetActive(false);
            if (rewardCanvas2 != null)
                rewardCanvas2.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Plastic"))
        {
            GameObject parentObject = other.transform.parent?.gameObject;
            GameObject objectToDestroy = parentObject ?? other.gameObject;

            if (objectsBeingDestroyed.Contains(objectToDestroy)) return;
            if (!objectToDestroy.activeInHierarchy) return;

            objectsBeingDestroyed.Add(objectToDestroy);
            destructionCount++;
            Destroy(objectToDestroy);
            StartCoroutine(RemoveFromTracking(objectToDestroy, 0.1f));

            if (destructionCount >= targetCount)
            {
                OnTargetCountReached();
                happy.SetSliderValue(happy.GetSliderValue()+0);
                nZero.SetSliderValue(nZero.GetSliderValue()+2);
            }
        }
    }
  

    IEnumerator RemoveFromTracking(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        objectsBeingDestroyed.Remove(obj);
    }

    void OnTargetCountReached()
    {
        TriggerReward();
    }

    void TriggerReward()
    {
        if (rewardMethod == RewardMethod.SingleCanvas)
        {
            if (rewardCanvas != null)
                StartCoroutine(ShowSingleCanvasTemporarily());
        }
        else
        {
            switch (dualBehavior)
            {
                case DualCanvasBehavior.ShowBoth: StartCoroutine(ShowDualCanvasesTemporarily()); break;
                case DualCanvasBehavior.ShowAlternating: ShowAlternatingCanvas(); break;
                case DualCanvasBehavior.ShowRandom: ShowRandomCanvas(); break;
            }
        }
    }

    IEnumerator ShowSingleCanvasTemporarily()
    {
        rewardCanvas.gameObject.SetActive(true);
        yield return HandleCanvasController(rewardCanvas);
    }

    IEnumerator ShowDualCanvasesTemporarily()
    {
        rewardCanvas1.gameObject.SetActive(true);
        rewardCanvas2.gameObject.SetActive(true);

        StartCoroutine(HandleCanvasController(rewardCanvas1));
        yield return HandleCanvasController(rewardCanvas2);
    }

    void ShowAlternatingCanvas()
    {
        Canvas canvasToShow = showCanvas1Next ? rewardCanvas1 : rewardCanvas2;
        showCanvas1Next = !showCanvas1Next;
        if (canvasToShow != null)
            StartCoroutine(ShowCanvasTemporarily(canvasToShow));
    }

    void ShowRandomCanvas()
    {
        Canvas canvasToShow = Random.Range(0, 2) == 0 ? rewardCanvas1 : rewardCanvas2;
        if (canvasToShow != null)
            StartCoroutine(ShowCanvasTemporarily(canvasToShow));
    }

    IEnumerator ShowCanvasTemporarily(Canvas targetCanvas)
    {
        targetCanvas.gameObject.SetActive(true);
        yield return HandleCanvasController(targetCanvas);
    }

    IEnumerator HandleCanvasController(Canvas targetCanvas)
    {
        CanvasButtonController buttonController = targetCanvas.GetComponent<CanvasButtonController>();
        if (buttonController == null)
            buttonController = targetCanvas.GetComponentInChildren<CanvasButtonController>();

        if (buttonController == null)
        {
            yield return new WaitForSeconds(canvasDisplayTime);
            targetCanvas.gameObject.SetActive(false);
        }
    }
}
