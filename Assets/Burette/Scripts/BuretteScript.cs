using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuretteController : MonoBehaviour
{
    [Header("Reading UI")]
    public TMP_Text readingText;
    public float buretteCapacityML = 50f;

    [Header("UI")]
    public Slider knobSlider;
    public Button refillButton;

    [Header("Scene References")]
    public Transform knob;
    public GameObject wDripping;

    [Tooltip("Assign the CHILD water mesh here, not the parent pivot.")]
    public Transform water;

    [Tooltip("Point at the bottom of the burette where liquid leaves. Defaults to the drip object.")]
    public Transform outlet;

    [Header("Knob Rotation")]
    public Vector3 knobRotationAxis = Vector3.up;
    public float knobMaxRotationDegrees = 180f;

    [Header("Dispensing")]
    public float dripThreshold = 1f;
    public float maxFlowRateMLPerSecond = 8f;
    public float receiverDetectionDistance = 1.25f;
    public LayerMask receiverLayers = ~0;

    [Header("Automatic Beaker Setup")]
    public bool autoConfigureNamedBeakers = true;
    public float defaultBeakerCapacityML = 50f;
    public Material receiverLiquidMaterial;

    [Header("Water Drain")]
    public float minimumWaterScaleY = 0.01f;

    private Quaternion knobStartRotation;
    private Vector3 fullWaterScale;
    private Vector3 fullWaterLocalPosition;
    private float remainingVolumeML;
    private bool isEmpty;

    public float RemainingVolumeML => remainingVolumeML;
    public bool IsDispensing { get; private set; }

    private void Start()
    {
        if (knob != null)
            knobStartRotation = knob.localRotation;

        if (water != null)
        {
            fullWaterScale = water.localScale;
            fullWaterLocalPosition = water.localPosition;
        }

        if (outlet == null && wDripping != null)
            outlet = wDripping.transform;

        remainingVolumeML = buretteCapacityML;
        SetStreamVisible(false);

        if (knobSlider != null)
            knobSlider.value = 0f;

        if (refillButton != null)
            refillButton.onClick.AddListener(ResetBurette);

        UpdateReadingText();
    }

    private void OnDestroy()
    {
        if (refillButton != null)
            refillButton.onClick.RemoveListener(ResetBurette);
    }

    private void Update()
    {
        if (knobSlider == null)
            return;

        float sliderValue = knobSlider.value;
        float opening = Mathf.Clamp01(sliderValue / 100f);

        RotateKnob(opening);
        HandleDispensing(sliderValue, opening);
        UpdateReadingText();
    }

    private void RotateKnob(float opening)
    {
        if (knob == null)
            return;

        float angle = opening * knobMaxRotationDegrees;
        knob.localRotation = knobStartRotation * Quaternion.AngleAxis(angle, knobRotationAxis);
    }

    private void HandleDispensing(float sliderValue, float opening)
    {
        BeakerFillController receiver = FindReceiverBelowOutlet();
        bool knobOpen = sliderValue > dripThreshold;
        bool canDispense = knobOpen && !isEmpty && receiver != null && !receiver.IsFull;

        IsDispensing = canDispense;
        SetStreamVisible(canDispense);

        if (!canDispense)
            return;

        float requestedML = maxFlowRateMLPerSecond * opening * Time.deltaTime;
        requestedML = Mathf.Min(requestedML, remainingVolumeML);
        float acceptedML = receiver.AddLiquid(requestedML);

        if (acceptedML > 0f)
            DrainBurette(acceptedML);
    }

    private BeakerFillController FindReceiverBelowOutlet()
    {
        if (outlet == null)
            return null;

        Vector3 origin = outlet.position + Vector3.down * 0.02f;
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                receiverDetectionDistance, receiverLayers, QueryTriggerInteraction.Collide))
            return null;

        BeakerFillController receiver =
            hit.collider.GetComponentInParent<BeakerFillController>();

        if (receiver != null)
            return receiver;

        if (!autoConfigureNamedBeakers || !LooksLikeBeaker(hit.collider.transform))
            return null;

        return BeakerFillController.CreateFor(
            hit.collider,
            receiverLiquidMaterial,
            defaultBeakerCapacityML);
    }

    private static bool LooksLikeBeaker(Transform candidate)
    {
        Transform current = candidate;
        while (current != null)
        {
            if (current.name.IndexOf("beaker", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            current = current.parent;
        }

        return false;
    }

    private void DrainBurette(float dispensedML)
    {
        remainingVolumeML = Mathf.Max(0f, remainingVolumeML - dispensedML);

        if (water != null && fullWaterScale.y > 0f)
        {
            float remainingRatio = buretteCapacityML <= 0f
                ? 0f
                : remainingVolumeML / buretteCapacityML;

            Vector3 scale = fullWaterScale;
            scale.y = Mathf.Lerp(minimumWaterScaleY, fullWaterScale.y, remainingRatio);
            water.localScale = scale;

            float drainedHeight = fullWaterScale.y - scale.y;
            Vector3 position = fullWaterLocalPosition;
            position.y -= drainedHeight * 0.5f;
            water.localPosition = position;
        }

        if (remainingVolumeML <= 0.001f)
        {
            remainingVolumeML = 0f;
            isEmpty = true;
            IsDispensing = false;
            SetStreamVisible(false);
        }
    }

    private void SetStreamVisible(bool visible)
    {
        if (wDripping != null && wDripping.activeSelf != visible)
            wDripping.SetActive(visible);
    }

    public void ResetBurette()
    {
        isEmpty = false;
        remainingVolumeML = buretteCapacityML;

        if (water != null)
        {
            water.localScale = fullWaterScale;
            water.localPosition = fullWaterLocalPosition;
        }

        SetStreamVisible(false);

        if (knobSlider != null)
            knobSlider.value = 0f;

        UpdateReadingText();
    }

    private void UpdateReadingText()
    {
        if (readingText != null)
            readingText.text = remainingVolumeML.ToString("F1") + " mL";
    }

    private void OnDrawGizmosSelected()
    {
        Transform point = outlet != null
            ? outlet
            : wDripping != null ? wDripping.transform : null;

        if (point == null)
            return;

        Gizmos.color = Color.cyan;
        Vector3 origin = point.position + Vector3.down * 0.02f;
        Gizmos.DrawLine(origin, origin + Vector3.down * receiverDetectionDistance);
    }
}
