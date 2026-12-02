using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    [SerializeField] private float defaultDuration = 0.05f;
    private Coroutine hitStopRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Trigger(float duration = -1f)
    {
        float waitTime = duration > 0f ? duration : defaultDuration;
        if (hitStopRoutine != null)
        {
            StopCoroutine(hitStopRoutine);
        }
        hitStopRoutine = StartCoroutine(HitStopRoutine(waitTime));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0f;
        try
        {
            yield return new WaitForSecondsRealtime(duration);
        }
        finally
        {
            Time.timeScale = 1f;
            hitStopRoutine = null;
        }
    }

    private void ResetTimeScale()
    {
        if (hitStopRoutine != null)
        {
            StopCoroutine(hitStopRoutine);
            hitStopRoutine = null;
        }
        Time.timeScale = 1f;
    }

    private void OnDisable()
    {
        ResetTimeScale();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        ResetTimeScale();
    }
}