using UnityEngine;
using UnityEngine.Events;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType { Sword, HealingPotion }

    [Header("物品")]
    [Tooltip("這個掉落物的種類")]
    public ItemType itemType = ItemType.Sword;

    [Tooltip("物品名稱，用於 Console 訊息")]
    public string itemName = "劍";

    [Header("撿取設定")]
    [Tooltip("掉落後幾秒內不能被撿取，避免生成時玩家剛好站在上面而立即撿走")]
    public float pickupDelay = 0.3f;

    [Header("事件")]
    [Tooltip("玩家撿到時觸發，可在 Inspector 拖入接收的物件與方法（例如 SwordSystem 的加入方法）。藥水不需要設定，會自動加入 PotionInventory")]
    public UnityEvent onPicked;

    private float spawnTime;
    private bool picked;

    private void Awake()
    {
        spawnTime = Time.time;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (picked) return;
        if (Time.time - spawnTime < pickupDelay) return;

        // 用 GetComponentInParent 判斷，玩家碰撞框在子物件上也能正確偵測
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        picked = true;
        Debug.Log($"[ItemPickup] 撿到 {itemName}（{itemType}）");

        // 藥水：自動加入 PotionInventory
        if (itemType == ItemType.HealingPotion)
        {
            PotionInventory inventory = FindFirstObjectByType<PotionInventory>();
            if (inventory != null)
                inventory.AddPotion();
            else
                Debug.LogWarning("[ItemPickup] 場景中找不到 PotionInventory");
        }

        onPicked?.Invoke();
        Destroy(gameObject);
    }
}