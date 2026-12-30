using UnityEngine;
using TMPro;

public class PotionInventory : MonoBehaviour
{
    [Header("設定")]
    [Tooltip("最多可攜帶的藥水數")]
    public int maxCount = 99;

    [Header("UI")]
    [Tooltip("顯示藥水數量的 TMP 文字")]
    public TMP_Text countText;

    [Tooltip("顯示用的按鍵提示（實際按鍵由 PlayerController 決定）")]
    public string drinkKeyLabel = "H";

    private int count;

    /// <summary>目前持有的藥水數量</summary>
    public int Count => count;

    void Start()
    {
        UpdateUI();
    }

    /// <summary>撿到藥水時呼叫</summary>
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

    /// <summary>喝藥的關鍵幀呼叫：扣除一瓶，成功回傳 true</summary>
    public bool TryUsePotion()
    {
        if (count <= 0) return false;

        count--;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (countText != null)
            countText.text = $"Potion x{count}  [{drinkKeyLabel}]";
    }
}