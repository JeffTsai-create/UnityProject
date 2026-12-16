using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("血量")]
    public int CurrentHealth;
    public int MaxHealth = 10;

    [Header("參考")]
    public Slider slider;

    private PlayerController playerController;

    /// <summary>血量是否已滿</summary>
    public bool IsFull => CurrentHealth >= MaxHealth;

    /// <summary>目前是否處於無敵狀態（翻滾中）</summary>
    public bool IsInvincible => playerController != null && playerController.IsInvincible;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Start()
    {
        CurrentHealth = MaxHealth;
        UpdateSlider();
    }

    /// <summary>扣血用負數，回血用正數（敵人攻擊的原本呼叫方式不變）</summary>
    public void ChangeHealth(int amount)
    {
        // 無敵中不接受扣血（回血不受影響）
        if (amount < 0 && IsInvincible)
        {
            Debug.Log($"[PlayerHealth] 翻滾無敵中，忽略 {-amount} 點傷害");
            return;
        }

        CurrentHealth += amount;

        // 限制在 0 ~ MaxHealth 之間，避免回血超過最大值或血量變成負數
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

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

    private void UpdateSlider()
    {
        if (slider == null) return;

        slider.maxValue = MaxHealth;
        slider.value = CurrentHealth;
    }
}