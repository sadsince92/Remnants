using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class AbilityUnlockUI : MonoBehaviour
{
    #region Notification Settings
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float displayDuration = 4f;
    [SerializeField] private float fadeOutDuration = 1f;
    #endregion

    #region Component References
    private CanvasGroup canvasGroup;
    #endregion

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    public void ShowNotification()
    {
        StopAllCoroutines();
        StartCoroutine(DisplayNotification());
    }

    private IEnumerator DisplayNotification()
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeInDuration));

        yield return new WaitForSeconds(displayDuration);

        yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);

            yield return null;
        }

        canvasGroup.alpha = endAlpha;
    }
}