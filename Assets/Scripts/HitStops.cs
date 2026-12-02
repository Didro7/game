
using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject completePanel;

    private bool freezing;

    public void Freeze(float seconds = 0.05f)
    {
        if (freezing || Time.timeScale == 0f || !JuiceSwitch.Enabled)
            return;

        StartCoroutine(FreezeRoutine(seconds));
    }

    private IEnumerator FreezeRoutine(float seconds)
    {
        freezing = true;
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(
            seconds
        );

        freezing = false;
        RestoreTime();
    }

    private bool IsPanelOpen()
    {
        return
            (pausePanel != null &&
             pausePanel.activeInHierarchy) ||

            (gameOverPanel != null &&
             gameOverPanel.activeInHierarchy) ||

            (completePanel != null &&
             completePanel.activeInHierarchy);
    }

    private void RestoreTime()
    {
        if (!IsPanelOpen())
            Time.timeScale = 1f;
    }

    private void OnDisable()
    {
        if (freezing)
        {
            freezing = false;
            RestoreTime();
        }
    }
}
