using UnityEngine;
// ▼ 新しいInput Systemのネームスペースを追加
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class GravityPlayer : MonoBehaviour
{
    [Header("Gravity Settings")]
    [SerializeField] private float baseGravity = 12f;

    [Header("Ground / Ceiling Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 checkSize = new Vector2(0.6f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    [Header("Visual Juice")]
    [SerializeField] private Transform visualTransform;
    [SerializeField] private float scaleLerpSpeed = 20f;

    [Header("Invincible Visual")]
    [SerializeField] private SpriteRenderer visualRenderer;
    [SerializeField] private float blinkInterval = 0.08f;

    private Rigidbody2D rb;
    private bool isGravityDown = true;
    private float targetScaleY = 1f;
    private float originalScaleX;

    private float blinkTimer;
    private Color originalColor;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = baseGravity;

        if (visualTransform == null) visualTransform = transform;
        originalScaleX = visualTransform.localScale.x;
        targetScaleY = visualTransform.localScale.y;

        if (visualRenderer == null)
        {
            visualRenderer = visualTransform.GetComponentInChildren<SpriteRenderer>();
        }
        if (visualRenderer != null)
        {
            originalColor = visualRenderer.color;
        }
    }

    void Update()
    {
        // ▼ 新しいInput Systemの書き方に変更（スペースキー ＆ 左クリック対応）
        bool isPressed = (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
                         (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        if (IsGrounded() && isPressed)
        {
            ToggleGravity();
        }

        // Xキー長押しで無敵入力を通知
        bool holdInvincible = Keyboard.current != null && Keyboard.current.xKey.isPressed;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetInvincibleInput(holdInvincible);
        }

        Vector3 currentScale = visualTransform.localScale;
        currentScale.y = Mathf.Lerp(currentScale.y, targetScaleY, Time.deltaTime * scaleLerpSpeed);
        visualTransform.localScale = currentScale;

        bool isInvincible = GameManager.Instance != null && GameManager.Instance.IsInvincible;
        UpdateInvincibleVisual(isInvincible);
    }

    void ToggleGravity()
    {
        isGravityDown = !isGravityDown;
        rb.gravityScale = isGravityDown ? baseGravity : -baseGravity;
        targetScaleY = isGravityDown ? Mathf.Abs(originalScaleX) : -Mathf.Abs(originalScaleX);
    }

    bool IsGrounded()
    {
        if (groundCheck == null) return true;
        Collider2D hit = Physics2D.OverlapBox(groundCheck.position, checkSize, 0f, groundLayer);
        return hit != null;
    }

    private void UpdateInvincibleVisual(bool isInvincible)
    {
        if (visualRenderer == null) return;

        if (!isInvincible)
        {
            visualRenderer.color = originalColor;
            blinkTimer = 0f;
            return;
        }

        blinkTimer += Time.deltaTime;
        if (blinkTimer >= blinkInterval)
        {
            blinkTimer = 0f;
            Color color = visualRenderer.color;
            color.a = (color.a > 0.6f) ? 0.35f : 1f;
            visualRenderer.color = color;
        }
    }

    // トリガー系の接触判定（障害物の Is Trigger が ON の場合）
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            if (GameManager.Instance != null && GameManager.Instance.IsInvincible)
            {
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                Time.timeScale = 0f;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, checkSize);
    }
}