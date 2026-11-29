using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    [Header("攻擊範圍")]
    public Transform attackPoint;
    public float attackRange = 1f;
    public LayerMask enemyLayer;
    public float cooldown = 1f;

    [Header("傷害")]
    [Tooltip("基礎傷害，建議 4 以上，倍率套用後差異才明顯")]
    public int attackDamage = 4;

    [Header("離子系統")]
    public SwordInventory inventory;
    public ReactionTable reactionTable;

    [Header("動畫")]
    public Animator animator;
    [Tooltip("Animator 攻擊狀態目前使用的佔位動畫（例如 sowrdAnimation）")]
    public AnimationClip defaultSwingClip;

    private AnimatorOverrideController overrideCtrl;
    private float timer;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        // 以目前的 Controller 建立 Override，之後可以替換攻擊動畫
        if (animator.runtimeAnimatorController != null)
        {
            overrideCtrl = new AnimatorOverrideController(animator.runtimeAnimatorController);
            animator.runtimeAnimatorController = overrideCtrl;
        }
    }

    private void OnEnable()
    {
        if (inventory != null) inventory.onSwordEquipped += ApplySword;
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.onSwordEquipped -= ApplySword;
    }

    private void Start()
    {
        // 若劍已在 SwordInventory.Start 裝備，這裡補套一次動畫
        if (inventory != null && inventory.CurrentSword != null)
            ApplySword(inventory.CurrentSword);
    }

    private void Update()
    {
        if (timer > 0) timer -= Time.deltaTime;
        HandleSwitchInput();
    }

    // ---------- 切換武器 ----------
    private void HandleSwitchInput()
    {
        if (inventory == null) return;

        // 攻擊中不能切換，避免動畫被換到一半
        if (IsAttacking) return;

        if (Input.GetKeyDown(KeyCode.E)) inventory.Next();
        if (Input.GetKeyDown(KeyCode.Q)) inventory.Prev();

        for (int i = 0; i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                inventory.EquipByIndex(i);
        }
    }

    private bool IsAttacking => animator.GetBool("isAttacking");

    /// <summary>切換劍時，替換攻擊狀態使用的動畫</summary>
    private void ApplySword(SwordData sword)
    {
        if (overrideCtrl == null || sword == null) return;
        if (sword.swingClip == null || defaultSwingClip == null) return;

        overrideCtrl[defaultSwingClip] = sword.swingClip;
    }

    // ---------- 攻擊 ----------
    /// <summary>攻擊輸入呼叫這個函式</summary>
    public void Attack()
    {
        if (timer <= 0 && inventory != null && inventory.CurrentSword != null)
        {
            animator.SetBool("isAttacking", true);
            timer = cooldown;
        }
    }

    /// <summary>揮劍動畫的「命中幀」Animation Event 呼叫</summary>
    public void DealDamage()
    {
        if (attackPoint == null || inventory == null || inventory.CurrentSword == null) return;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in enemies)
        {
            if (enemy.isTrigger) continue;

            Enemy_Health enemyHealth = enemy.GetComponentInParent<Enemy_Health>();
            if (enemyHealth == null) continue;

            Enemy_Ion enemyIon = enemy.GetComponentInParent<Enemy_Ion>();
            int damage = CalculateDamage(enemyIon);

            // 只扣血，與打擊次數無關
            enemyHealth.ChangeHealth(-damage);
        }
    }

    /// <summary>揮劍動畫的「結束幀」Animation Event 呼叫</summary>
    public void finishAttacking()
    {
        animator.SetBool("isAttacking", false);
    }

    // ---------- 離子傷害 ----------
    private int CalculateDamage(Enemy_Ion enemyIon)
    {
        if (enemyIon == null || reactionTable == null)
            return attackDamage;

        // 每次都讀取「目前」的劍，切換後克制關係立即改變
        IonAnion swordAnion = inventory.CurrentSword.anion;
        Solubility sol = reactionTable.GetSolubility(enemyIon.cation, swordAnion);
        float multiplier = reactionTable.GetMultiplier(sol);

        int damage = Mathf.Max(1, Mathf.RoundToInt(attackDamage * multiplier));
        Debug.Log($"[溶解] {enemyIon.cation} + {swordAnion} → {sol}，傷害 {damage}");
        return damage;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}