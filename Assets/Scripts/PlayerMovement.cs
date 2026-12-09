using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    private float keyboardInput;
    private float mobileInput;
    private bool facingRight = true;

    public float invulnerableDuration = 2f;
    private bool isInvulnerable = false;
    private SpriteRenderer spriteRenderer;

    public float jumpForce = 12f;
    private bool isGrounded;
    private bool wasGrounded;
    public UnityEngine.Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask whatIsGround;

    [Header("Low Health Screen Shake")]
    public LowHealthCameraShake lowHealthShake;

    [Header("Juice Effects (Animation Prefabs)")]
    public GameObject jumpEffectPrefab;
    public GameObject landEffectPrefab;
    public GameObject walkDustPrefab;
    public Transform feetEffectPoint;
    public float walkDustInterval = 0.2f;
    private float walkDustTimer = 0f;

    [Header("Dissolve Shader")]
    public float dissolveDelay = 0.6f;
    public float dissolveDuration = 1.2f;
    private MaterialPropertyBlock propBlock;
    private static readonly int DissolveAmountID = Shader.PropertyToID("_DissolveAmount");

    [Header("Revive / Death UI")]
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private Button reviveAdButton;
    [SerializeField] private Button restartLevelButton;
    [SerializeField] private bool allowOnlyOneRevivePerRun = true;

    public UnityEngine.Transform firePoint;
    public GameObject bulletPrefab;
    public float attackCooldown = 0.8f;
    private float nextAttackTime = 0f;

    public int maxHealth = 3;
    public int currentHealth;
    public TMPro.TextMeshProUGUI healthText;
    private bool isDead = false;
    private bool hasUsedRevive = false;
    private Coroutine dissolveCoroutine;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        propBlock = new MaterialPropertyBlock();
        SetDissolve(0f);

        currentHealth = maxHealth;
        UpdateHealthUI();

        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }

        if (reviveAdButton != null)
        {
            reviveAdButton.onClick.RemoveAllListeners();
            reviveAdButton.onClick.AddListener(OnReviveAdButtonClicked);
        }

        if (restartLevelButton != null)
        {
            restartLevelButton.onClick.RemoveAllListeners();
            restartLevelButton.onClick.AddListener(RestartCurrentLevel);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvulnerable) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthUI();

        if (currentHealth > 0)
        {
            if (lowHealthShake != null && currentHealth == 1)
            {
                lowHealthShake.TriggerLowHealthShake();
            }

            if (anim != null) anim.SetTrigger("Hurt");

            StartCoroutine(InvulnerabilityRoutine());
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.playerHurtClip);
        }
        else
        {
            if (lowHealthShake != null)
            {
                lowHealthShake.StopShake();
            }
            Die();
        }
    }

    IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;

        float elapsedTime = 0f;
        while (elapsedTime < invulnerableDuration)
        {
            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = (color.a == 1f) ? 0.4f : 1f;
                spriteRenderer.color = color;
            }

            yield return new WaitForSeconds(0.15f);
            elapsedTime += 0.15f;
        }

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }

        isInvulnerable = false;
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "" + currentHealth;
        }
    }

    void Die()
    {
        if (lowHealthShake != null)
        {
            lowHealthShake.StopShake();
        }

        if (isDead) return;
        isDead = true;
        AudioManager.Instance?.PlaySFX(AudioManager.Instance.playerDeathClip, false);

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        if (anim != null) anim.SetTrigger("Die");

        if (dissolveCoroutine != null)
        {
            StopCoroutine(dissolveCoroutine);
        }
        dissolveCoroutine = StartCoroutine(DissolveRoutine());

        OpenRevivePanel();
    }

    private void OpenRevivePanel()
    {
        if (revivePanel != null)
        {
            revivePanel.SetActive(true);

            if (reviveAdButton != null)
            {
                bool canRevive = (!allowOnlyOneRevivePerRun || !hasUsedRevive);
                reviveAdButton.gameObject.SetActive(canRevive);
                reviveAdButton.interactable = canRevive;
            }
        }
        else
        {
            StartCoroutine(RestartLevelAfterDelay(2f));
        }
    }

    public void OnReviveAdButtonClicked()
    {
        if (!isDead) return;
        if (allowOnlyOneRevivePerRun && hasUsedRevive) return;

        if (AdManager.Instance != null)
        {
            // Награда выдаётся строго внутри callback
            AdManager.Instance.ShowRewarded(() =>
            {
                ApplyReviveReward();
            });
        }
        else
        {
            // Фолбэк, если AdManager ещё не добавлен на сцену
            ApplyReviveReward();
        }
    }

    private void ApplyReviveReward()
    {
        if (dissolveCoroutine != null)
        {
            StopCoroutine(dissolveCoroutine);
            dissolveCoroutine = null;
        }

        SetDissolve(0f);

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }

        currentHealth = maxHealth;
        UpdateHealthUI();

        isDead = false;
        hasUsedRevive = true;

        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }

        if (anim != null)
        {
            anim.ResetTrigger("Die");
            anim.Play("SoldierIdle", 0, 0f);
        }

        StartCoroutine(InvulnerabilityRoutine());
    }

    public void RestartCurrentLevel()
    {
        if (revivePanel != null)
        {
            revivePanel.SetActive(false);
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    IEnumerator DissolveRoutine()
    {
        yield return new WaitForSeconds(dissolveDelay);

        float elapsed = 0f;
        while (elapsed < dissolveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dissolveDuration);
            SetDissolve(t);
            yield return null;
        }

        SetDissolve(1f);
    }

    private void SetDissolve(float value)
    {
        if (spriteRenderer == null) return;
        if (propBlock == null) propBlock = new MaterialPropertyBlock();

        spriteRenderer.GetPropertyBlock(propBlock);
        propBlock.SetFloat(DissolveAmountID, value);
        spriteRenderer.SetPropertyBlock(propBlock);
    }

    IEnumerator RestartLevelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        RestartCurrentLevel();
    }

    void Update()
    {
        if (isDead) return;

        keyboardInput = Input.GetAxisRaw("Horizontal");
        float moveInput = keyboardInput != 0 ? keyboardInput : mobileInput;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (moveInput > 0 && !facingRight)
            Flip();
        else if (moveInput < 0 && facingRight)
            Flip();

        wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

        if (isGrounded && !wasGrounded)
        {
            SpawnEffect(landEffectPrefab, GetFeetPosition());
        }

        if (isGrounded && Mathf.Abs(moveInput) > 0.1f)
        {
            walkDustTimer -= Time.deltaTime;
            if (walkDustTimer <= 0f)
            {
                SpawnEffect(walkDustPrefab, GetFeetPosition());
                walkDustTimer = walkDustInterval;
            }
        }
        else
        {
            walkDustTimer = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }

        anim.SetBool("isWalking", moveInput != 0);
    }

    public void StartMoving(float direction)
    {
        mobileInput = direction;
    }

    public void StopMoving()
    {
        mobileInput = 0f;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            wasGrounded = false;
            SpawnEffect(jumpEffectPrefab, GetFeetPosition());
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.jumpClip);
        }
    }

    private Vector3 GetFeetPosition()
    {
        return feetEffectPoint != null ? feetEffectPoint.position : groundCheck.position;
    }

    private void SpawnEffect(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;

        GameObject obj = ObjectPool.Instance != null
            ? ObjectPool.Instance.Get(prefab, position, Quaternion.identity)
            : Instantiate(prefab, position, Quaternion.identity);

        Vector3 scale = obj.transform.localScale;
        scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        obj.transform.localScale = scale;
    }

    public void TryAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        AudioManager.Instance?.PlaySFX(AudioManager.Instance.shootClip);
        anim.SetTrigger("Attack");
        StartCoroutine(ShootWithDelay(0.6f));
    }

    IEnumerator ShootWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (bulletPrefab && firePoint)
        {
            GameObject newBullet = ObjectPool.Instance != null
                ? ObjectPool.Instance.Get(bulletPrefab, firePoint.position, firePoint.rotation)
                : Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            Bullet bulletScript = newBullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                float direction = facingRight ? 1f : -1f;
                bulletScript.SetDirection(direction);
            }
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}