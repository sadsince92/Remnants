using UnityEngine;
using System.Collections;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    private bool isFrozen;
    public bool IsFrozen => isFrozen;

    [SerializeField] private float hitStopDuration = 0.05f;

    private void Awake()
    {
        Instance = this;
    }

    public void Freeze()
    {
        if (isFrozen || Time.timeScale == 0f)
        {
            return;
        }

        StartCoroutine(FreezeRoutine(hitStopDuration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;

        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousTimeScale;

        isFrozen = false;
    }

    private void OnDisable()
    {
        if (isFrozen)
        {
            Time.timeScale = 1f;
            isFrozen = false;
        }
    }
}