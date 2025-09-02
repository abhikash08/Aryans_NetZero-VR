using UnityEngine;
using UnityEngine.UI;

public class SliderControllerNetZero : MonoBehaviour
{
    private Slider slider;
    private static float savedValue = 20f;

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (slider == null)
        {
            Debug.LogError($"Slider component not found on {gameObject.name}.");
            enabled = false;
            return;
        }

        slider.minValue = 0f;
        slider.maxValue = 100f;
        slider.wholeNumbers = true;
        slider.value = savedValue;
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float newValue)
    {
        savedValue = newValue;
    }

    public void SetSliderValue(float newValue)
    {
        if (slider != null)
        {
            slider.value = Mathf.Clamp(newValue, 0f, 100f);
        }
    }

    public float GetSliderValue()
    {
        if (slider != null)
        {
            return slider.value;
        }
        return savedValue;
    }

    void OnDestroy()
    {
        if (slider != null)
        {
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}