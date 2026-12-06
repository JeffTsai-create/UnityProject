using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyHUD : MonoBehaviour
{
    [Header("資料來源")]
    [Tooltip("拖入掛有 PlayerKeys 的玩家物件")]
    public PlayerKeys playerKeys;

    [Header("UI 參考")]
    [Tooltip("拖入 KeyIcon（Image）")]
    public Image keyIcon;
    [Tooltip("拖入 KeyNameText（TextMeshPro - Text (UI)）")]
    public TMP_Text keyNameText;
    [Tooltip("拖入 HintText（TextMeshPro - Text (UI)）")]
    public TMP_Text hintText;

    [Header("文字設定")]
    [Tooltip("沒有鑰匙時顯示的文字")]
    public string emptyText = "No Key";
    [Tooltip("提示列格式：{0} 目前編號，{1} 鑰匙總數")]
    public string hintFormat = "{0}/{1}  [F] Switch  [G] Open";

    void Awake()
    {
        // 沒有手動指定時，自動尋找場景中的 PlayerKeys
        if (playerKeys == null)
            playerKeys = FindFirstObjectByType<PlayerKeys>();

        if (playerKeys == null)  Debug.LogWarning("[KeyHUD] 找不到 PlayerKeys，請指定 Player Keys 欄位");
        if (keyIcon == null)     Debug.LogWarning("[KeyHUD] keyIcon 尚未指定");
        if (keyNameText == null) Debug.LogWarning("[KeyHUD] keyNameText 尚未指定");
        if (hintText == null)    Debug.LogWarning("[KeyHUD] hintText 尚未指定");
    }

    void OnEnable()
    {
        if (playerKeys != null)
            playerKeys.onChanged += Refresh;
    }

    void OnDisable()
    {
        if (playerKeys != null)
            playerKeys.onChanged -= Refresh;
    }

    void Start()
    {
        // 開始時依照目前狀態更新一次
        Refresh();
    }

    /// <summary>從 PlayerKeys 讀取目前狀態並更新 HUD</summary>
    public void Refresh()
    {
        if (playerKeys == null || playerKeys.Selected == null)
        {
            Clear();
            return;
        }

        SetKey(playerKeys.Selected, playerKeys.SelectedIndex + 1, playerKeys.Keys.Count);
    }

    /// <summary>更新 HUD 顯示指定的鑰匙</summary>
    /// <param name="key">目前的鑰匙</param>
    /// <param name="index">目前選取的編號（從 1 開始）</param>
    /// <param name="total">持有的鑰匙總數</param>
    public void SetKey(KeyData key, int index, int total)
    {
        if (key == null)
        {
            Clear();
            return;
        }

        if (keyIcon != null)
        {
            keyIcon.sprite = key.icon;
            keyIcon.enabled = key.icon != null;
            keyIcon.preserveAspect = true;
        }

        if (keyNameText != null)
            keyNameText.text = key.keyName;

        if (hintText != null)
            hintText.text = string.Format(hintFormat, index, total);

        if (key.icon == null)
            Debug.LogWarning($"[KeyHUD] {key.keyName} 沒有指定 icon");
    }

    /// <summary>沒有任何鑰匙時清空 HUD</summary>
    public void Clear()
    {
        if (keyIcon != null)
        {
            keyIcon.sprite = null;
            keyIcon.enabled = false;
        }

        if (keyNameText != null)
            keyNameText.text = emptyText;

        if (hintText != null)
            hintText.text = "";
    }
}