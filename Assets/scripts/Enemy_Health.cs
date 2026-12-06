using UnityEngine;
using UnityEngine.UI;

public class Enemy_Health : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 10;
    public Slider slider;

    [Tooltip("滿血時的血條顏色")]
    public Color fullColor = Color.green;
    [Tooltip("快沒血時的血條顏色")]
    public Color lowColor = Color.red;

    private Image fillImage;
    private bool isDead;

    private void Start()
    {
        if (slider == null)
            slider = GetComponentInChildren<Slider>(true);

        currentHealth = maxHealth;

        if (slider != null)
        {
            slider.minValue = 0;
            slider.maxValue = maxHealth;
            fillImage = slider.fillRect != null ? slider.fillRect.GetComponent<Image>() : null;
        }

        UpdateBar();
    }

    public void ChangeHealth(int amount)
    {
        if (isDead) return;

        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        UpdateBar();

        if (currentHealth <= 0)
            Die();
    }

    private void UpdateBar()
    {
        if (slider != null)
        {
            slider.maxValue = maxHealth;
            slider.value = Mathf.Max(0, currentHealth);
        }

        if (fillImage != null && maxHealth > 0)
        {
            float ratio = Mathf.Clamp01((float)currentHealth / maxHealth);
            fillImage.color = Color.Lerp(lowColor, fullColor, ratio);
        }
    }

    private void Die()
    {
        isDead = true;

        // 掉落劍（沒有 Enemy_Drop 就跳過）
        Enemy_Drop drop = GetComponent<Enemy_Drop>();
        if (drop != null) drop.DropSword();

        // 掉落鑰匙（沒有 Enemy_KeyDrop 就跳過）
        Enemy_KeyDrop keyDrop = GetComponent<Enemy_KeyDrop>();
        if (keyDrop != null) keyDrop.DropKeys();

        Destroy(gameObject);
    }
}