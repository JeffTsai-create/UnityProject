using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int CurrentHealth;
    public int MaxHealth = 10;
    public Slider slider;

    /// <summary>血量是否已滿</summary>
    public bool IsFull => CurrentHealth >= MaxHealth;

    void Start()
    {
        CurrentHealth = MaxHealth;
        UpdateSlider();
    }

    /// <summary>扣血用負數，回血用正數（敵人攻擊的原本呼叫方式不變）</summary>
    public void ChangeHealth(int amount)
    {
        CurrentHealth += amount;

        // 避免回血超過最大值
        if (CurrentHealth > MaxHealth)
            CurrentHealth = MaxHealth;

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