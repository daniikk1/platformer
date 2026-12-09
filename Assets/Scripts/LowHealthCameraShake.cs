using UnityEngine;

public class LowHealthCameraShake : MonoBehaviour
{
    [Header("Low HP Shake Settings")]
    public float shakeMagnitude = 0.08f;   // начальная сила тряски
    public float shakeFrequency = 22f;     // частота дрожания
    public float shakeDuration = 1.5f;     // сколько секунд длится тряска с затуханием

    private float remainingTime = 0f;
    private Vector3 lastOffset = Vector3.zero;
    private float seed;

    void Awake()
    {
        seed = Random.Range(0f, 100f);
    }

    public void TriggerLowHealthShake(float customDuration = -1f)
    {
        remainingTime = customDuration > 0f ? customDuration : shakeDuration;
    }

    public void StopShake()
    {
        remainingTime = 0f;
        ClearOffset();
    }

    void LateUpdate()
    {
        ClearOffset();

        if (remainingTime <= 0f) return;

        remainingTime -= Time.unscaledDeltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            return;
        }

        float normalized = Mathf.Clamp01(remainingTime / shakeDuration);
        float currentMagnitude = shakeMagnitude * normalized;

        float time = Time.unscaledTime * shakeFrequency;
        float offsetX = (Mathf.PerlinNoise(seed, time) - 0.5f) * 2f * currentMagnitude;
        float offsetY = (Mathf.PerlinNoise(seed + 17.3f, time) - 0.5f) * 2f * currentMagnitude;

        lastOffset = new Vector3(offsetX, offsetY, 0f);
        transform.localPosition += lastOffset;
    }

    private void ClearOffset()
    {
        if (lastOffset != Vector3.zero)
        {
            transform.localPosition -= lastOffset;
            lastOffset = Vector3.zero;
        }
    }

    void OnDisable()
    {
        StopShake();
    }
}