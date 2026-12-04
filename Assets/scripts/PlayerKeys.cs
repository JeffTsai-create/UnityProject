using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKeys : MonoBehaviour
{
    [Tooltip("切換下一把鑰匙的按鍵")]
    public KeyCode cycleKey = KeyCode.F;

    /// <summary>鑰匙數量或選取改變時通知 HUD 更新</summary>
    public event Action onChanged;

    private readonly List<KeyData> keys = new List<KeyData>();
    private int selected = -1;

    public IReadOnlyList<KeyData> Keys => keys;
    public int SelectedIndex => selected;
    public KeyData Selected => (selected >= 0 && selected < keys.Count) ? keys[selected] : null;

    private void Update()
    {
        if (Input.GetKeyDown(cycleKey))
            CycleNext();
    }

    /// <summary>撿到鑰匙時呼叫</summary>
    public void AddKey(KeyData key)
    {
        if (key == null) return;

        keys.Add(key);
        if (selected < 0) selected = 0;

        Debug.Log($"[鑰匙] 獲得 {key.keyName}");
        onChanged?.Invoke();
    }

    /// <summary>按 F 切換到下一把鑰匙</summary>
    public void CycleNext()
    {
        if (keys.Count == 0) return;

        selected = (selected + 1) % keys.Count;
        onChanged?.Invoke();
    }

    /// <summary>開箱成功後呼叫，消耗目前選取的鑰匙</summary>
    public void ConsumeSelected()
    {
        if (Selected == null) return;

        keys.RemoveAt(selected);
        selected = keys.Count == 0 ? -1 : Mathf.Clamp(selected, 0, keys.Count - 1);
        onChanged?.Invoke();
    }
}
