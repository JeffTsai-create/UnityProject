using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SwordPickup : MonoBehaviour
{
    [Tooltip("這個撿劍點對應的劍，掉落時由 ChestLoot 或 Enemy_Drop 自動指定")]
    public SwordData sword;

    [Tooltip("留空時會自動尋找場景中的 SwordInventory")]
    public SwordInventory inventory;

    private bool picked;

    /// <summary>生成後由掉落來源呼叫，設定這把劍的資料與圖示</summary>
    public void Init(SwordData data)
    {
        sword = data;

        if (inventory == null)
            inventory = FindAnyObjectByType<SwordInventory>();

        ApplyIcon();
    }

    private void Start()
    {
        if (inventory == null)
            inventory = FindAnyObjectByType<SwordInventory>();

        ApplyIcon();
    }

    private void ApplyIcon()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sword != null && sword.icon != null)
            sr.sprite = sword.icon;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (picked) return;

        // 用 GetComponentInParent，碰撞體在子物件上也能判斷
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        if (sword == null)
        {
            Debug.LogWarning("[撿劍] 這個掉落物沒有指定 SwordData", this);
            return;
        }

        if (inventory == null)
        {
            Debug.LogWarning("[撿劍] 場景中找不到 SwordInventory", this);
            return;
        }

        picked = true;
        inventory.Unlock(sword);
        Debug.Log($"[撿劍] 獲得 {sword.swordName}", this);

        Destroy(gameObject);
    }
}