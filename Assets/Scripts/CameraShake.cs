
using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 originalPosition;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake(
        float duration = 0.2f,
        float strength = 0.08f)
    {
        if (!JuiceSwitch.Enabled) return;
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            transform.localPosition = originalPosition;
        }

        shakeRoutine = StartCoroutine(
            ShakeCoroutine(duration, strength)
        );
    }

    private IEnumerator ShakeCoroutine(
        float duration,
        float strength)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (Time.timeScale == 0f)
            {
                yield return null;
                continue;
            }

            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            float power =
                strength * (1f - progress);

            Vector2 random = Random.insideUnitCircle;

            Vector3 offset = new Vector3(
                random.x * power,
                random.y * power,
                0f
            );

            transform.localPosition =
                originalPosition + offset;

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeRoutine = null;
    }

    private void OnDisable()
    {
        transform.localPosition = originalPosition;
    }
}
