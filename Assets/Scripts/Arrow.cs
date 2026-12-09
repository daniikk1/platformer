using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;
    public float lifeTime = 4f;

    private float direction = 1f;
    private float timer = 0f;
    private Vector3 initialScale;
    private bool scaleInitialized = false;
    private bool isReleased = false;

    void Awake()
    {
        initialScale = transform.localScale;
        scaleInitialized = true;
    }

    void OnEnable()
    {
        timer = 0f;
        isReleased = false;
        direction = 1f;
        if (scaleInitialized)
        {
            transform.localScale = initialScale;
        }
    }

    public void SetDirection(float dir)
    {
        direction = dir;
        if (!scaleInitialized)
        {
            initialScale = transform.localScale;
            scaleInitialized = true;
        }

        Vector3 scale = initialScale;
        scale.x = direction < 0 ? -Mathf.Abs(initialScale.x) : Mathf.Abs(initialScale.x);
        transform.localScale = scale;
    }

    void Update()
    {
        if (isReleased) return;

        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        timer += Time.deltaTime;
        if (lifeTime > 0f && timer >= lifeTime)
        {
            Release();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isReleased) return;

        if (collision.CompareTag("Player"))
        {
            PlayerMovement player = collision.GetComponent<PlayerMovement>() ?? collision.GetComponentInParent<PlayerMovement>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            Release();
            return;
        }

        if (collision.CompareTag("Wall") ||
            collision.CompareTag("Ground") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Ground") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            Release();
        }
    }

    private void Release()
    {
        if (isReleased) return;
        isReleased = true;

        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.ReturnToPool(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}