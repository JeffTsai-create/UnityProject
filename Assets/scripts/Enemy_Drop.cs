using UnityEngine;

public class Enemy_Drop : MonoBehaviour
{
    [Tooltip("這個敵人掉落的劍")]
    public SwordData swordToDrop;

    [Tooltip("撿劍物件的 Prefab")]
    public SwordPickup pickupPrefab;

    [Tooltip("掉落機率，1 = 一定掉落")]
    [Range(0f, 1f)] public float dropChance = 1f;

    public SwordInventory inventory;

    private bool hasDropped;

    private void Awake()
    {
        if (inventory == null)
            inventory = FindFirstObjectByType<SwordInventory>();
    }

    /// <summary>敵人死亡時由 Enemy_Health 呼叫</summary>
    public void DropSword()
    {
        if (hasDropped) return;          // 防止同一幀被打兩次時掉兩次
        hasDropped = true;

        if (pickupPrefab == null || swordToDrop == null) return;

        // 已經擁有這把劍，就不掉落
        if (inventory != null && inventory.IsUnlocked(swordToDrop)) return;

        if (Random.value > dropChance) return;

        SwordPickup pickup = Instantiate(pickupPrefab, transform.position, Quaternion.identity);
        pickup.sword = swordToDrop;
        pickup.inventory = inventory;
    }
}