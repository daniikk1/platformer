using UnityEngine;

public class Bullet : MonoBehaviour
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
        CheckHit(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isReleased) return;
        CheckHit(collision.gameObject);
    }

    void CheckHit(GameObject hitObject)
    {
        if (hitObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            SimpleEnemy orc = hitObject.GetComponent<SimpleEnemy>() ?? hitObject.GetComponentInParent<SimpleEnemy>();
            if (orc != null)
            {
                orc.TakeDamage(damage);
                Release();
                return;
            }

            SkeletonArcher skeleton = hitObject.GetComponent<SkeletonArcher>() ?? hitObject.GetComponentInParent<SkeletonArcher>();
            if (skeleton != null)
            {
                skeleton.TakeDamage(damage);
                Release();
                return;
            }

            Lancer lancer = hitObject.GetComponent<Lancer>() ?? hitObject.GetComponentInParent<Lancer>();
            if (lancer != null)
            {
                lancer.TakeDamage(damage);
                Release();
                return;
            }
        }

        if (hitObject.CompareTag("Wall") ||
            hitObject.CompareTag("Ground") ||
            hitObject.layer == LayerMask.NameToLayer("Ground") ||
            hitObject.layer == LayerMask.NameToLayer("Obstacle"))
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