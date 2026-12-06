using System.Collections.Generic;
using UnityEngine;

public class Enemy_KeyDrop : MonoBehaviour
{
    [System.Serializable]
    public class Drop
    {
        public KeyData key;
        [Range(0f, 1f)] public float chance = 0.3f;
    }

    [Tooltip("撿鑰匙的 Prefab（KeyPickup）")]
    public KeyPickup pickupPrefab;

    [Tooltip("可能掉落的鑰匙清單，每一項各自判定機率")]
    public List<Drop> drops = new List<Drop>();

    private bool hasDropped;

    /// <summary>敵人死亡時由 Enemy_Health 呼叫</summary>
    public void DropKeys()
    {
        Debug.Log($"[掉落檢查] {name} DropKeys 被呼叫，Pickup={pickupPrefab}, Drops數={drops.Count}");

        if (hasDropped) return;
        hasDropped = true;

        if (pickupPrefab == null) return;

        foreach (Drop d in drops)
        {
            if (d.key == null) continue;
            if (UnityEngine.Random.value > d.chance) continue;

            Vector3 pos = transform.position + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), 0f, 0f);
            KeyPickup pickup = Instantiate(pickupPrefab, pos, Quaternion.identity);
            pickup.key = d.key;

            Debug.Log($"[掉落] 掉出 {d.key.keyName}");
        }
    }
}