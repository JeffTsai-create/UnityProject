using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LootEntry
{
    [Tooltip("方便辨識的名稱，例如 劍、治療藥水")]
    public string name = "劍";
    [Tooltip("掉落物的 Prefab（劍請用 SwordPickup）")]
    public GameObject pickupPrefab;
    [Tooltip("掉落機率 0~1，1 代表必定掉落")]
    [Range(0f, 1f)] public float chance = 1f;

    [Tooltip("只有掉劍時才需要填：這一筆要掉的是哪一把劍")]
    public SwordData swordToDrop;
}

public class ChestLoot : MonoBehaviour
{
    [Header("掉落表")]
    [Tooltip("每個項目各自獨立抽籤，可能全掉、部分掉或都不掉")]
    public List<LootEntry> loots = new List<LootEntry>();

    [Header("掉落位置")]
    [Tooltip("相對寶箱中心的偏移，負的 Y 代表掉在寶箱下方")]
    public Vector2 dropOffset = new Vector2(0f, -0.6f);
    [Tooltip("掉落物散開的半徑")]
    public float scatterRadius = 0.3f;

    [Header("設定")]
    [Tooltip("勾選後此寶箱只會掉落一次")]
    public bool dropOnlyOnce = true;

    private bool hasDropped;

    /// <summary>寶箱開啟時呼叫（在 Chest 的 On Opened 事件中指定）</summary>
    public void DropLoot()
    {
        if (dropOnlyOnce && hasDropped) return;
        hasDropped = true;

        foreach (LootEntry loot in loots)
        {
            if (loot.pickupPrefab == null)
            {
                Debug.LogWarning($"[ChestLoot] {loot.name} 沒有指定 Pickup Prefab", this);
                continue;
            }

            if (UnityEngine.Random.value > loot.chance) continue;

            Vector2 spawnPos = (Vector2)transform.position + dropOffset
                             + UnityEngine.Random.insideUnitCircle * scatterRadius;

            GameObject obj = Instantiate(loot.pickupPrefab, spawnPos, Quaternion.identity);

            // 如果掉落物是劍，把這一筆指定的 SwordData 傳進去
            SwordPickup swordPickup = obj.GetComponent<SwordPickup>();
            if (swordPickup != null)
            {
                if (loot.swordToDrop == null)
                    Debug.LogWarning($"[ChestLoot] {loot.name} 是劍，但 Sword To Drop 沒有指定", this);

                swordPickup.Init(loot.swordToDrop);
            }

            Debug.Log($"[ChestLoot] 掉落 {loot.name}", this);
        }
    }
}