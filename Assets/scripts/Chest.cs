using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Chest : MonoBehaviour
{
    [Header("寶箱（陰離子）")]
    public IonAnion chestAnion = IonAnion.Cl;

    [Header("互動")]
    [Tooltip("站在寶箱旁邊按此鍵，用目前選取的鑰匙開箱")]
    public KeyCode openKey = KeyCode.G;

    [Header("外觀")]
    public SpriteRenderer spriteRenderer;
    public Sprite closedSprite;
    public Sprite openSprite;

    [Header("開啟後")]
    public UnityEvent onOpened;

    private PlayerKeys playerKeys;   // 玩家在範圍內時才有值
    private bool isOpen;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isOpen || playerKeys == null) return;

        if (Input.GetKeyDown(openKey))
            TryOpen();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerKeys keys = other.GetComponentInParent<PlayerKeys>();
        if (keys != null) playerKeys = keys;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerKeys>() != null)
            playerKeys = null;
    }

    private void TryOpen()
    {
        KeyData key = playerKeys.Selected;

        if (key == null)
        {
            Debug.Log("[寶箱] 你沒有鑰匙");
            return;
        }

        if (PrecipitationRules.Precipitates(key.ion, chestAnion))
        {
            playerKeys.ConsumeSelected();
            isOpen = true;

            if (spriteRenderer != null && openSprite != null)
                spriteRenderer.sprite = openSprite;

            Debug.Log($"[沉澱] {PrecipitationRules.KeyFormula(key.ion)} + {PrecipitationRules.ChestFormula(chestAnion)} → 沉澱！寶箱開啟");
            onOpened?.Invoke();
        }
        else
        {
            // 失敗不消耗鑰匙，學生可以按 F 換別把試
            Debug.Log($"[寶箱] {key.keyName} 無法開啟，不會沉澱");
        }
    }
}