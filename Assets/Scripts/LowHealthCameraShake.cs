using UnityEngine;

public class LowHealthCameraShake : MonoBehaviour
{
    [Header("Low HP Shake Settings")]
    public float shakeMagnitude = 0.08f;   // сила тряски при 1 HP (держи небольшой для читаемости)
    public float shakeFrequency = 22f;     // частота дрожания
    public bool shakeOnlyWhenMoving = false;

    private bool isLowHealthActive = false;
    private Vector3 initialLocalPos;
    private float seed;

    void Awake()
    {
        initialLocalPos = transform.localPosition;
        seed = Random.Range(0f, 100f);
    }

    public void SetLowHealthShake(bool active)
    {
        isLowHealthActive = active;
        if (!active)
        {
            transform.localPosition = initialLocalPos;
        }
    }

    void LateUpdate()
    {
        if (!isLowHealthActive)
        {
            if (transform.localPosition != initialLocalPos)
            {
                transform.localPosition = initialLocalPos;
            }
            return;
        }

        float time = Time.time * shakeFrequency;
        float offsetX = (Mathf.PerlinNoise(seed, time) - 0.5f) * 2f * shakeMagnitude;
        float offsetY = (Mathf.PerlinNoise(seed + 17.3f, time) - 0.5f) * 2f * shakeMagnitude;

        transform.localPosition = initialLocalPos + new Vector3(offsetX, offsetY, 0f);
    }

    void OnDisable()
    {
        transform.localPosition = initialLocalPos;
    }
}