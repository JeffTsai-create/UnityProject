using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("血量")]
    public int CurrentHealth;
    public int MaxHealth = 10;

    [Header("參考")]
    public Slider slider;
    [Tooltip("與 Player_Combat 使用同一個 DamagePopup Prefab")]
    public DamagePopup popupPrefab;

    [Header("傷害顯示")]
    [Tooltip("數字出現位置相對於角色中心的偏移")]
    public Vector3 popupOffset = new Vector3(0f, 1f, 0f);
    [Tooltip("受傷時角色變紅的顏色")]
    public Color hurtColor = new Color(1f, 0.4f, 0.4f);
    public float hurtFlashTime = 0.1f;

    private PlayerController playerController;
    private SpriteRenderer spriteRenderer;
    private Coroutine flashRoutine;

    private static readonly Color DamageColor = new Color(1f, 0.25f, 0.25f);
    private static readonly Color HealColor = new Color(0.3f, 1f, 0.3f);
    private static readonly Color MissColor = new Color(0.75f, 0.75f, 0.75f);

    /// <summary>血量是否已滿</summary>
    public bool IsFull => CurrentHealth >= MaxHealth;

    /// <summary>目前是否處於無敵狀態（翻滾中）</summary>
    public bool IsInvincible => playerController != null && playerController.IsInvincible;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        CurrentHealth = MaxHealth;
        UpdateSlider();
    }

    /// <summary>扣血用負數，回血用正數（敵人攻擊的原本呼叫方式不變）</summary>
    public void ChangeHealth(int amount)
    {
        // 無敵中不接受扣血，顯示 MISS
        if (amount < 0 && IsInvincible)
        {
            ShowPopup("MISS", MissColor);
            return;
        }

        int before = CurrentHealth;
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0, MaxHealth);
        int realChange = CurrentHealth - before;

        if (realChange < 0)
        {
            // 顯示實際扣掉的量，例如剩 1 點時顯示 -1
            ShowPopup($"-{-realChange}", DamageColor);
            PlayHurtFlash();
        }
        else if (realChange > 0)
        {
            ShowPopup($"+{realChange}", HealColor);
        }

        UpdateSlider();

        if (CurrentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    /// <summary>喝藥水回血，不會超過最大值</summary>
    public void Heal(int amount)
    {
        if (amount <= 0) return;

        ChangeHealth(amount);
        Debug.Log($"[PlayerHealth] 回復 {amount}，目前 HP {CurrentHealth}/{MaxHealth}");
    }

    private void ShowPopup(string content, Color color)
    {
        if (popupPrefab == null)
        {
            Debug.LogWarning("[PlayerHealth] 尚未指定 Popup Prefab，無法顯示數字", this);
            return;
        }

        DamagePopup popup = Instantiate(popupPrefab, transform.position + popupOffset, Quaternion.identity);
        popup.SetupText(content, color);
    }

    private void PlayHurtFlash()
    {
        if (spriteRenderer == null) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(HurtFlashRoutine());
    }

    private IEnumerator HurtFlashRoutine()
    {
        spriteRenderer.color = hurtColor;
        yield return new WaitForSeconds(hurtFlashTime);
        spriteRenderer.color = Color.white;
        flashRoutine = null;
    }

    private void UpdateSlider()
    {
        if (slider == null) return;

        slider.maxValue = MaxHealth;
        slider.value = CurrentHealth;
    }
}