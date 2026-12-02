
using UnityEngine;
using UnityEngine.Rendering;
using TMPro;

public class JuiceSwitch : MonoBehaviour
{
    public static bool Enabled { get; private set; } = true;

    [Header("References")]
    [SerializeField] private Volume postVolume;
    [SerializeField] private TMP_Text buttonText;

    private void Awake()
    {
        Enabled = true;
        UpdateVisuals();
    }

    public void ToggleEffects()
    {
        Enabled = !Enabled;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (postVolume != null)
            postVolume.enabled = Enabled;

        if (buttonText != null)
        {
            buttonText.text = Enabled
                ? "FX: ON"
                : "FX: OFF";
        }
    }
}
