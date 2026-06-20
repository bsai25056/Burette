using TMPro;
using UnityEngine;

public class BeakerFillController : MonoBehaviour
{
    [Header("Liquid")]
    public Transform liquidVisual;
    public float capacityML = 100f;
    public float startingVolumeML;

    [Tooltip("Optional label displaying the current beaker volume.")]
    public TMP_Text volumeText;

    private Vector3 fullLiquidScale;
    private Vector3 fullLiquidLocalPosition;
    private float currentVolumeML;

    public float CurrentVolumeML => currentVolumeML;
    public bool IsFull => currentVolumeML >= capacityML - 0.001f;

    private void Awake()
    {
        CaptureLiquidVisual();
        SetStartingVolume();
    }

    public static BeakerFillController CreateFor(
        Collider targetCollider,
        Material liquidMaterial,
        float defaultCapacityML)
    {
        if (targetCollider == null)
            return null;

        BeakerFillController existing =
            targetCollider.GetComponentInParent<BeakerFillController>();
        if (existing != null)
            return existing;

        Transform host = targetCollider.transform;
        GameObject liquidObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        liquidObject.name = "Auto Liquid";
        liquidObject.transform.SetParent(host, false);

        Collider primitiveCollider = liquidObject.GetComponent<Collider>();
        if (primitiveCollider != null)
            Destroy(primitiveCollider);

        PositionLiquidInside(targetCollider, liquidObject.transform);

        Renderer liquidRenderer = liquidObject.GetComponent<Renderer>();
        if (liquidRenderer != null && liquidMaterial != null)
            liquidRenderer.sharedMaterial = liquidMaterial;

        BeakerFillController controller =
            host.gameObject.AddComponent<BeakerFillController>();
        controller.Configure(liquidObject.transform, defaultCapacityML, 0f);
        return controller;
    }

    public void Configure(Transform visual, float newCapacityML, float initialVolumeML)
    {
        liquidVisual = visual;
        capacityML = Mathf.Max(0.01f, newCapacityML);
        startingVolumeML = Mathf.Clamp(initialVolumeML, 0f, capacityML);
        CaptureLiquidVisual();
        SetStartingVolume();
    }

    private static void PositionLiquidInside(Collider targetCollider, Transform liquid)
    {
        if (targetCollider is BoxCollider box)
        {
            float liquidHeight = box.size.y * 0.8f;
            float bottom = box.center.y - box.size.y * 0.5f;

            liquid.localPosition = new Vector3(
                box.center.x,
                bottom + liquidHeight * 0.5f,
                box.center.z);
            liquid.localRotation = Quaternion.identity;
            liquid.localScale = new Vector3(
                box.size.x * 0.8f,
                liquidHeight * 0.5f,
                box.size.z * 0.8f);
            return;
        }

        liquid.localPosition = Vector3.zero;
        liquid.localRotation = Quaternion.identity;
        liquid.localScale = new Vector3(0.8f, 0.4f, 0.8f);
    }

    private void CaptureLiquidVisual()
    {
        if (liquidVisual == null)
            return;

        fullLiquidScale = liquidVisual.localScale;
        fullLiquidLocalPosition = liquidVisual.localPosition;
    }

    private void SetStartingVolume()
    {
        currentVolumeML = Mathf.Clamp(startingVolumeML, 0f, capacityML);
        UpdateLiquidVisual();
    }

    public float AddLiquid(float requestedML)
    {
        if (requestedML <= 0f || capacityML <= 0f || IsFull)
            return 0f;

        float acceptedML = Mathf.Min(requestedML, capacityML - currentVolumeML);
        currentVolumeML += acceptedML;
        UpdateLiquidVisual();
        return acceptedML;
    }

    public void ResetBeaker()
    {
        currentVolumeML = Mathf.Clamp(startingVolumeML, 0f, capacityML);
        UpdateLiquidVisual();
    }

    private void UpdateLiquidVisual()
    {
        float fillRatio = capacityML <= 0f
            ? 0f
            : Mathf.Clamp01(currentVolumeML / capacityML);

        if (liquidVisual != null)
        {
            Vector3 scale = fullLiquidScale;
            scale.y = fullLiquidScale.y * fillRatio;
            liquidVisual.localScale = scale;

            Vector3 position = fullLiquidLocalPosition;
            position.y -= fullLiquidScale.y * (1f - fillRatio) * 0.5f;
            liquidVisual.localPosition = position;
            liquidVisual.gameObject.SetActive(fillRatio > 0.001f);
        }

        if (volumeText != null)
            volumeText.text = currentVolumeML.ToString("F1") + " mL";
    }
}
