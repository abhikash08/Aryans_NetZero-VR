using UnityEngine;
using UnityEngine.UI;  // For accessing UI Image components
using UnityEngine.SceneManagement;

public class Induction_mission : MonoBehaviour
{
    // References to the SliderController scripts on other canvases
    [SerializeField] private SliderControllerHappy happy;  // Reference to SliderControllerHappy
    [SerializeField] private SliderControllerNetZero nZero;  // Reference to SliderControllerNetZero

    // References to RawImage components for color checking
    public RawImage image1;  // Reference to the first RawImage
    public RawImage image2;  // Reference to the second RawImage
    
    // Target hex color to compare the RawImages against
    public string targetHexColor = "#4CAF50";  // Target hex color (example: green)
    
    private Color targetColor;  // The Color equivalent of the target hex color

    void Start()
    {
        // Convert hex to Color
        targetColor = HexToColor(targetHexColor);

        // Ensure the SliderController references are properly assigned
        if (happy == null || nZero == null)
        {
            Debug.LogError("Slider references are not assigned in the Inspector.");
        }
    }

    void Update()
    {
        // Check if both RawImages have the target color
        if (image1.color == targetColor && image2.color == targetColor)
        {
            // Set slider values if the colors match
            if (happy != null)
                happy.SetSliderValue(85);

            if (nZero != null)
                nZero.SetSliderValue(39);

            // Call LoadNext after 5 seconds
            Invoke("LoadNext", 5f);
        }
    }

    // Function to convert hex color to Unity Color
    private Color HexToColor(string hex)
    {
        if (hex.StartsWith("#"))
        {
            hex = hex.Substring(1);
        }

        byte r = (byte)(System.Convert.ToByte(hex.Substring(0, 2), 16));
        byte g = (byte)(System.Convert.ToByte(hex.Substring(2, 2), 16));
        byte b = (byte)(System.Convert.ToByte(hex.Substring(4, 2), 16));
        byte a = (byte)(hex.Length == 8 ? System.Convert.ToByte(hex.Substring(6, 2), 16) : 255);

        return new Color32(r, g, b, a);
    }

    // The function to be called when both images match the target color
    private void LoadNext()
    {
        // Load the next scene
        SceneManager.LoadScene("OxidationPond");
    }
}
