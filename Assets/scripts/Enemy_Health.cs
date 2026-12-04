using UnityEngine;
using UnityEngine.UI;

public class Enemy_Health : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth = 10;
    public Slider slider;

    [Tooltip("血條顏色：滿血時的顏色")]
    public Color fullColor = Color.green;
    [Tooltip("血條顏色：快沒血時的顏色")]
    public Color lowColor = Color.red;

    private Image fillImage;
    private bool isDead;

    private void Start()
    {
        // 自動抓取子物件中的血條，Prefab 不需要手動拖參照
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
        {
            Die();
        }
    }

    /// <summary>更新血條長度與顏色</summary>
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

        Enemy_Drop drop = GetComponent<Enemy_Drop>();
        if (drop != null) drop.DropSword();
        Enemy_KeyDrop keyDrop = GetComponent<Enemy_KeyDrop>();
        if (keyDrop != null) keyDrop.DropKeys();
        Destroy(gameObject);
    }
}