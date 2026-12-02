
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HitFlash : MonoBehaviour
{
    [SerializeField]
    private float flashDuration = 0.08f;

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock block;
    private Coroutine routine;

    private static readonly int FlashID =
        Shader.PropertyToID("_FlashAmount");

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();

        SetFlash(0f);
    }

    public void Flash()
{
        if (!JuiceSwitch.Enabled) return;
        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetFlash(1f);

        yield return new WaitForSecondsRealtime(
            flashDuration
        );

        SetFlash(0f);
        routine = null;
    }

    private void SetFlash(float amount)
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.GetPropertyBlock(block);
        block.SetFloat(FlashID, amount);
        spriteRenderer.SetPropertyBlock(block);
    }

    private void OnDisable()
    {
        SetFlash(0f);
    }
}
