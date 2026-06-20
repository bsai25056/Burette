using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Connects a Slider's value to a Text/TMP label entirely through code.
/// No need to wire anything in the Inspector's OnValueChanged event list.
/// Just assign the references below and this handles the rest in Start().
/// </summary>
public class SliderValueDisplay : MonoBehaviour
{
    [Header("References")]
    public Slider slider;

    [Tooltip("Use this if you're using legacy UI Text.")]
    public Text legacyText;

    [Tooltip("Use this if you're using TextMeshPro.")]
    public TMP_Text tmpText;

    [Header("Display Options")]
    [Tooltip("Optional suffix, e.g. '%' to show '45%'.")]
    public string suffix = "%";

    [Tooltip("Round to whole number instead of showing decimals.")]
    public bool roundToInt = true;

    void Start()
    {
        if (slider == null)
        {
            Debug.LogWarning("SliderValueDisplay: No slider assigned.");
            return;
        }

        // Hook up the listener in code instead of the Inspector.
        slider.onValueChanged.AddListener(UpdateText);

        // Initialize the label immediately with the slider's current value.
        UpdateText(slider.value);
    }

    void OnDestroy()
    {
        // Clean up the listener if this object is destroyed.
        if (slider != null)
            slider.onValueChanged.RemoveListener(UpdateText);
    }

    private void UpdateText(float value)
    {
        string display = roundToInt
            ? Mathf.RoundToInt(value).ToString()
            : value.ToString("F1");

        display += suffix;

        if (legacyText != null)
            legacyText.text = display;

        if (tmpText != null)
            tmpText.text = display;
    }
}