using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SwordInventory : MonoBehaviour
{
    [Tooltip("遊戲中所有的劍，順序就是 Q/E 的切換順序")]
    public List<SwordData> allSwords = new List<SwordData>();

    [Tooltip("每次開始遊戲時一定擁有的劍")]
    public SwordData startingSword;

    [Tooltip("是否保存收集進度到下次遊戲。關閉時每次開始都只有起始劍")]
    public bool persistProgress = false;

    public event Action<SwordData> onSwordEquipped;   // 裝備時通知（換動畫）
    public event Action<SwordData> onSwordUnlocked;   // 撿到新劍時通知（可用來顯示提示）

    private readonly List<SwordData> unlocked = new List<SwordData>();
    private SwordData current;
    private const string SaveKey = "UnlockedSwordIDs";

    public IReadOnlyList<SwordData> Unlocked => unlocked;
    public SwordData CurrentSword => current;

    private void Start()
    {
        unlocked.Clear();
        current = null;

        if (persistProgress)
        {
            LoadProgress();
        }
        else
        {
            // 不保存進度：清除舊的存檔，避免上次的劍被讀回來
            PlayerPrefs.DeleteKey(SaveKey);
        }

        // 每次開始都一定擁有起始劍
        if (startingSword != null && !unlocked.Contains(startingSword))
        {
            unlocked.Add(startingSword);
            SortUnlocked();
        }

        SaveProgress();

        if (unlocked.Count > 0) Equip(unlocked[0]);
    }

    public bool IsUnlocked(SwordData sword) => unlocked.Contains(sword);

    /// <summary>撿到劍時呼叫。已擁有的劍不會重複加入。</summary>
    public void Unlock(SwordData sword)
    {
        if (sword == null || IsUnlocked(sword)) return;

        unlocked.Add(sword);
        SortUnlocked();
        SaveProgress();
        onSwordUnlocked?.Invoke(sword);

        if (current == null) Equip(sword);
    }

    public void Equip(SwordData sword)
    {
        if (sword == null || !unlocked.Contains(sword)) return;
        current = sword;
        onSwordEquipped?.Invoke(current);
    }

    /// <summary>依已擁有劍的順序裝備（0 開始）</summary>
    public void EquipByIndex(int index)
    {
        if (index >= 0 && index < unlocked.Count) Equip(unlocked[index]);
    }

    public void Next()
    {
        if (unlocked.Count <= 1) return;   // 只有一把劍時不需切換
        int i = unlocked.IndexOf(current);
        Equip(unlocked[(i + 1) % unlocked.Count]);
    }

    public void Prev()
    {
        if (unlocked.Count <= 1) return;
        int i = unlocked.IndexOf(current);
        Equip(unlocked[(i - 1 + unlocked.Count) % unlocked.Count]);
    }

    private void SortUnlocked()
    {
        unlocked.Sort((a, b) => allSwords.IndexOf(a).CompareTo(allSwords.IndexOf(b)));
    }

    // ---------- 存檔 ----------
    private void SaveProgress()
    {
        if (!persistProgress) return;

        PlayerPrefs.SetString(SaveKey, string.Join(",", unlocked.Select(s => s.swordId)));
        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        string data = PlayerPrefs.GetString(SaveKey, "");
        if (string.IsNullOrEmpty(data)) return;

        foreach (var id in data.Split(','))
        {
            var sword = allSwords.FirstOrDefault(s => s.swordId == id);
            if (sword != null && !unlocked.Contains(sword)) unlocked.Add(sword);
        }
        SortUnlocked();
    }

    [ContextMenu("清除劍的存檔（測試用）")]
    private void ClearSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        unlocked.Clear();
        current = null;
        Debug.Log("已清除劍的收集進度");
    }
}