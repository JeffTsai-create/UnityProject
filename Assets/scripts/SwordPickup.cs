using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SwordPickup : MonoBehaviour
{
    [Tooltip("這個撿劍點對應的劍，掉落時由 Enemy_Drop 自動指定")]
    public SwordData sword;

    [Tooltip("留空時會自動尋找場景中的 SwordInventory")]
    public SwordInventory inventory;

    private void Start()
    {
        // 掉落生成時沒有指定 Inventory，就自動尋找場景中的那一個
        if (inventory == null)
            inventory = FindFirstObjectByType<SwordInventory>();

        // 依 SwordData 自動換成對應的劍圖示
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sword != null && sword.icon != null)
            sr.sprite = sword.icon;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (inventory == null || sword == null) return;
        Debug.Log($"[撿劍] 碰到 {other.name}，Tag: {other.tag}");
        // 以下維持原本程式碼
        inventory.Unlock(sword);
        Debug.Log($"[撿劍] 獲得 {sword.swordName}");
        Destroy(gameObject);
        
    }
}
