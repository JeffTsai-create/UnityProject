using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    public float speed = 5f;
    public int FacingDirection = 1;

    [Header("參考")]
    public Animator animator;
    public Player_Combat playerCombat;
    public Transform attackPoint;

    [Header("翻滾")]
    public float rollSpeed = 10f;
    [Tooltip("翻滾結束後的冷卻時間（秒）")]
    public float rollCooldown = 0.6f;
    [Tooltip("保險時間：若 Animation Event 沒有觸發，最多翻滾這麼久就會強制結束")]
    public float rollMaxTime = 0.6f;
    public KeyCode rollKey = KeyCode.R;
    [Header("翻滾碰撞")]
    [Tooltip("敵人所在的 Layer 名稱，需與 Tags and Layers 一致")]
    public string enemyLayerName = "Enemy";
    [Header("喝藥水")]
    public KeyCode drinkKey = KeyCode.H;
    public int healAmount = 5;
    [Tooltip("喝藥保險時間：若 Animation Event 沒有觸發，最多鎖定這麼久")]
    public float drinkMaxTime = 1.0f;

    public bool isDrinking;
    private float drinkTimer;
    private PlayerHealth playerHealth;
    private PotionInventory potionInventory;    
    private int playerLayer = -1;
    private int enemyLayer = -1;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;
    private Vector2 lastDir = Vector2.down;

    private bool isKnockedBack = false;

    private bool isRolling;
    // 翻滾期間為無敵狀態
    public bool IsInvincible => isRolling;
    private Vector2 rollDir;
    private float rollTimer;
    private float rollCooldownTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerLayer = gameObject.layer;
        enemyLayer = LayerMask.NameToLayer(enemyLayerName);
        if (enemyLayer == -1)
            Debug.LogWarning($"[PlayerController] 找不到 Layer「{enemyLayerName}」，翻滾無法忽略敵人碰撞");
        playerHealth = GetComponent<PlayerHealth>();
        potionInventory = FindFirstObjectByType<PotionInventory>();

    if (potionInventory == null)
        Debug.LogWarning("[PlayerController] 場景中找不到 PotionInventory");
    }

    void Update()
    {
        // 被擊退時暫停所有控制
        if (isKnockedBack) return;

        // 冷卻計時
        if (rollCooldownTimer > 0) rollCooldownTimer -= Time.deltaTime;

        // ----- 讀取移動輸入 -----
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // 記住最後的移動方向（翻滾沒按方向時使用）
        if (movement.sqrMagnitude > 0.01f)
            lastDir = movement.normalized;

        animator.SetFloat("movement.x", movement.x);
        animator.SetFloat("movement.y", movement.y);
        animator.SetFloat("Speed", movement.magnitude);

        // ----- 翻滾 -----
        HandleRoll();

        // ----- 喝藥 -----
        HandleDrink();

        // 翻滾或喝藥中不處理面向與攻擊
        if (isRolling || isDrinking)
        {
            UpdateSpriteFlip(false, false);
            return;
        }

        // 記住最後面向
        if (movement.x > 0)
            FacingDirection = 1;
        else if (movement.x < 0)
            FacingDirection = -1;

        // 讓 attackPoint 跟著面向左右切換
        if (attackPoint != null)
        {
            Vector3 pos = attackPoint.localPosition;
            pos.x = Mathf.Abs(pos.x) * FacingDirection;
            attackPoint.localPosition = pos;
        }

        bool isRunning = movement.sqrMagnitude > 0.01f;

        // 判斷目前是否正在播放揮劍動畫
        bool isAttacking = animator.GetCurrentAnimatorStateInfo(0).IsName("sowrdAnimation");

        UpdateSpriteFlip(isRunning, isAttacking);

        // 攻擊
        if (Input.GetKeyDown(KeyCode.Space) && playerCombat != null)
        {
            playerCombat.Attack();
        }
    }

    // ---------- 翻滾 ----------
    private void HandleRoll()
    {
        if (isRolling)
        {
            rollTimer -= Time.deltaTime;
            if (rollTimer <= 0f) EndRoll();   // 保險機制
            return;
        }

        bool canRoll = Input.GetKeyDown(rollKey)
                    && rollCooldownTimer <= 0f
                    && !animator.GetBool("isAttacking");

        if (canRoll) StartRoll();
        
    }

    private void StartRoll()
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        // 有按方向就往那個方向翻，沒按就往最後移動的方向翻
        rollDir = input.sqrMagnitude > 0.01f ? input.normalized : lastDir;

        // 翻滾方向同步面向
        if (rollDir.x > 0.1f) FacingDirection = 1;
        else if (rollDir.x < -0.1f) FacingDirection = -1;

        isRolling = true;
        rollTimer = rollMaxTime;

        animator.SetTrigger("Roll");
        animator.SetBool("isRolling", true);
        SetEnemyCollision(false);   // 翻滾中忽略與敵人的碰撞
    }

    /// <summary>PlayerFlip 最後一幀的 Animation Event 呼叫，也會由保險機制呼叫</summary>
    public void EndRoll()
    {
        if (!isRolling) return;
        SetEnemyCollision(true);    // 翻滾結束，恢復碰撞
        isRolling = false;
        rollCooldownTimer = rollCooldown;
        animator.SetBool("isRolling", false);
    }

    // ---------- 面向與翻轉 ----------
    // 依照目前狀態決定 SpriteRenderer 的翻轉
    // Idle、Attack 素材原本朝右；Run 素材原本朝左
    void UpdateSpriteFlip(bool isRunning, bool isAttacking)
    {
        if (spriteRenderer == null) return;

        // 所有素材都朝右，面向左(-1)時才翻轉
        spriteRenderer.flipX = FacingDirection == -1;
    }

    // ---------- 物理移動 ----------
    void FixedUpdate()
    {
        if (isKnockedBack) return;

        if (isRolling)
        {
            // 翻滾時使用翻滾速度，忽略一般移動輸入
            rb.linearVelocity = rollDir * rollSpeed;
            return;
        }
        if (isDrinking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = movement.normalized * speed;
    }

    // ---------- 擊退 ----------
    public void ApplyKnockback(Transform attackerTransform, float knockbackForce, float knockbackDuration)
    {
        // 翻滾中不接受擊退
        if (IsInvincible) return;
        StartCoroutine(KnockbackRoutine(attackerTransform, knockbackForce, knockbackDuration));
    }

    private IEnumerator KnockbackRoutine(Transform attackerTransform, float force, float duration)
    {
        isKnockedBack = true;

        // 擊退中若正在翻滾，直接結束翻滾，避免狀態卡住
        if (isRolling) EndRoll();
        if (isDrinking) EndDrink();
        // 玩家座標減去敵人座標 = 遠離敵人的方向
        Vector2 knockbackDirection = (transform.position - attackerTransform.position).normalized;
        rb.linearVelocity = knockbackDirection * force;

        yield return new WaitForSeconds(duration);

        rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }
    private void SetEnemyCollision(bool enableCollision)
    {
        if (enemyLayer < 0) return;

        // Ignore = true 表示忽略碰撞，所以要取反
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, !enableCollision);
    }

    // 角色被停用（例如死亡）時，確保碰撞恢復，避免之後的場景異常
    void OnDisable()
    {
        SetEnemyCollision(true);
    }
    // ---------- 喝藥水 ----------
    private void HandleDrink()
    {
        if (isDrinking)
        {
            drinkTimer -= Time.deltaTime;
            if (drinkTimer <= 0f) EndDrink();   // 保險機制
            return;
        }

        if (!Input.GetKeyDown(drinkKey)) return;

        // 翻滾中、攻擊中、已滿血、沒有藥水時都不能喝
        bool isAttacking = animator.GetCurrentAnimatorStateInfo(0).IsName("sowrdAnimation");
        if (isRolling || isAttacking) return;
        if (playerHealth == null || playerHealth.IsFull) return;
        if (potionInventory == null || potionInventory.Count <= 0)
        {
            Debug.Log("[藥水] 沒有藥水了");
            return;
        }

        StartDrink();
    }

    private void StartDrink()
    {
        isDrinking = true;
        drinkTimer = drinkMaxTime;
        rb.linearVelocity = Vector2.zero;

        animator.SetTrigger("Drink");
        animator.SetBool("isDrinking", true);
    }

    /// <summary>喝藥動畫的關鍵幀呼叫（瓶子碰到嘴巴時）</summary>
    /// <summary>喝藥動畫的關鍵幀呼叫（瓶子碰到嘴巴時）</summary>
    public void OnDrinkEffect()
    {
        if (potionInventory == null || !potionInventory.TryUsePotion()) return;

        if (playerHealth != null)
            playerHealth.Heal(healAmount);
    }

    /// <summary>喝藥動畫最後一幀呼叫，也會由保險機制呼叫</summary>
    public void EndDrink()
    {
        if (!isDrinking) return;

        isDrinking = false;
        animator.SetBool("isDrinking", false);
    }
}