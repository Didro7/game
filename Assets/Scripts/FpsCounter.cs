
using UnityEngine;
using TMPro;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;

    private float elapsed;
    private int frames;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        frames++;
        elapsed += Time.unscaledDeltaTime;

        if (elapsed < 0.5f)
            return;

        float fps = frames / elapsed;

        if (fpsText != null)
        {
            fpsText.text =
                Mathf.RoundToInt(fps) + " FPS";
        }

        frames = 0;
        elapsed = 0f;
    }
}
