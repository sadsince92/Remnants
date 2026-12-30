using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AirJumpOutline : MonoBehaviour
{
    #region Outline Settings
    [SerializeField] private float holdDuration = 0.1f;
    [SerializeField] private float fadeDuration = 0.1f;
    #endregion

    #region Component References
    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;
    private Coroutine outlineCoroutine;

    private static readonly int OutlineStrength =
        Shader.PropertyToID("_OutlineStrength");
    #endregion

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        propertyBlock = new MaterialPropertyBlock();

        SetOutlineStrength(0f);
    }

    public void PlayOutline()
    {
        if (outlineCoroutine != null)
        {
            StopCoroutine(outlineCoroutine);
        }

        outlineCoroutine = StartCoroutine(OutlineRoutine());
    }

    private IEnumerator OutlineRoutine()
    {
        SetOutlineStrength(1f);

        yield return new WaitForSecondsRealtime(holdDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float strength = Mathf.Lerp(
                1f, 0f, elapsed / fadeDuration
            );

            SetOutlineStrength(strength);

            yield return null;
        }

        SetOutlineStrength(0f);
        outlineCoroutine = null;
    }

    private void SetOutlineStrength(float strength)
    {
        spriteRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(OutlineStrength, strength);
        spriteRenderer.SetPropertyBlock(propertyBlock);
    }

    private void OnDisable()
    {
        if (outlineCoroutine != null)
        {
            StopCoroutine(outlineCoroutine);
            outlineCoroutine = null;
        }

        SetOutlineStrength(0f);
    }
}