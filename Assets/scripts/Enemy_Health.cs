using UnityEngine;
using UnityEngine.UI;

public class Enemy_Health : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;
    public Slider slider;

    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        slider.maxValue = maxHealth;
        slider.value = currentHealth;
    }

    public void ChangeHealth(int amount)
    {
        // 已經死亡就不再處理，避免同一幀被多次命中時重複掉落
        if (isDead) return;

        currentHealth += amount;
        slider.value = currentHealth;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        // 死亡前先掉落劍（沒有 Enemy_Drop 的敵人就不會掉）
        Enemy_Drop drop = GetComponent<Enemy_Drop>();
        if (drop != null) drop.DropSword();

        Destroy(gameObject);
    }
}
