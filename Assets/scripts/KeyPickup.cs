using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class KeyPickup : MonoBehaviour
{
    [Tooltip("這個撿取物對應的鑰匙，掉落時由 Enemy_KeyDrop 指定")]
    public KeyData key;

    private void Start()
    {
        // 依 KeyData 自動套用圖示，所有鑰匙可共用同一張圖
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && key != null && key.icon != null)
            sr.sprite = key.icon;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 玩家的 PlayerKeys 可能在父物件上，所以往上找
        PlayerKeys keys = other.GetComponentInParent<PlayerKeys>();
        if (keys == null || key == null) return;

        keys.AddKey(key);
        Destroy(gameObject);
    }
}