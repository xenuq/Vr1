using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public enum HeatLevel { Off, Low, Medium, High }

/// Ручка плиты: каждое нажатие переключает нагрев (выкл -> слабый -> средний -> сильный).
/// Повесить вместе с XRSimpleInteractable.
[RequireComponent(typeof(XRSimpleInteractable))]
public class StoveKnob : MonoBehaviour
{
    public HeatLevel heat = HeatLevel.Off;
    public Renderer burner;
    public Color[] burnerColors = new Color[4];

    public System.Action<HeatLevel> OnHeatChanged;

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Cycle());
    }

    void Cycle()
    {
        heat = (HeatLevel)(((int)heat + 1) % 4);
        transform.localRotation = Quaternion.Euler(0, -60f * (int)heat, 0);
        burner.material.color = burnerColors[(int)heat];
        OnHeatChanged?.Invoke(heat);
    }
}
