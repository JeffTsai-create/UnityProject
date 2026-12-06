using UnityEngine;
using TMPro;

public class PotionInventory : MonoBehaviour
{
    [Header("參考")]
    [Tooltip("拖入掛有 PlayerHealth 的玩家物件（沒指定會自動尋找）")]
    public PlayerHealth playerHealth;

    [Header("設定")]
    [Tooltip("使用藥水的按鍵")]
    public KeyCode drinkKey = KeyCode.H;
    [Tooltip("每瓶藥水回復的血量（須配合 PlayerHealth 的 Max Health，例如 Max Health 為 10 時建議設 3）")]
    public int healAmount = 3;
    [Tooltip("最多可攜帶的藥水數")]
    public int maxCount = 99;

    [Header("UI")]
    [Tooltip("顯示藥水數量的 TMP 文字")]
    public TMP_Text countText;

    private int count;

    /// <summary>目前持有的藥水數量</summary>
    public int Count => count;

    void Awake()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth == null)
            Debug.LogWarning("[PotionInventory] 找不到 PlayerHealth，請指定 Player Health 欄位");
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(drinkKey))
            Drink();
    }

    /// <summary>撿到藥水時呼叫（ItemPickup 會自動呼叫）</summary>
    public void AddPotion()
    {
        if (count >= maxCount)
        {
            Debug.Log("[藥水] 藥水已達上限");
            return;
        }

        count++;
        Debug.Log($"[藥水] 獲得治療藥水，目前 {count} 瓶");
        UpdateUI();
    }

    /// <summary>喝一瓶藥水回血</summary>
    public void Drink()
    {
        if (playerHealth == null)
        {
            Debug.LogWarning("[藥水] 找不到 PlayerHealth，無法使用藥水");
            return;
        }

        if (count <= 0)
        {
            Debug.Log("[藥水] 沒有藥水了");
            return;
        }

        if (playerHealth.IsFull)
        {
            Debug.Log("[藥水] 血量已滿，不需要使用");
            return;
        }

        count--;
        playerHealth.Heal(healAmount);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (countText != null)
            countText.text = $"Healing Potion x{count}  [{drinkKey}]";
    }
}