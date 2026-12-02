using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Reaction Table")]
public class ReactionTable : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public IonCation cation;
        public IonAnion anion;
        public Solubility solubility;
        public string product;          // 給老師看，例如 "MgF2"
        [TextArea] public string note;
    }

    [Header("溶解度資料")]
    public List<Entry> entries = new List<Entry>();

    [Header("傷害倍率")]
    [Tooltip("易溶：溶解，大傷害")]
    public float solubleMultiplier = 2.5f;
    [Tooltip("難溶：溶不掉，小傷害")]
    public float insolubleMultiplier = 0.5f;

    private Dictionary<(IonCation, IonAnion), Entry> lookup;

    // 在 Inspector 修改 entries 後，清除快取，下次查詢時重新建立
    private void OnValidate() => lookup = null;

    private void OnEnable() => BuildLookup();

    private void BuildLookup()
    {
        lookup = new Dictionary<(IonCation, IonAnion), Entry>();
        foreach (var e in entries)
        {
            if (e == null) continue;
            var key = (e.cation, e.anion);
            if (!lookup.ContainsKey(key)) lookup.Add(key, e);
            else Debug.LogWarning($"[溶解度表] 重複的組合：{e.cation}-{e.anion}，只使用第一筆");
        }
    }

    /// <summary>查詢溶解度。表中沒有的組合會顯示警告，並預設視為難溶。</summary>
    public Solubility GetSolubility(IonCation cation, IonAnion anion)
    {
        if (lookup == null) BuildLookup();

        if (lookup.TryGetValue((cation, anion), out var e))
            return e.solubility;

        Debug.LogWarning($"[溶解度表] 找不到 {cation}-{anion}，預設視為難溶，請到 ReactionTable 補上這一組");
        return Solubility.Insoluble;
    }

    /// <summary>依溶解度回傳傷害倍率</summary>
    public float GetMultiplier(Solubility s)
    {
        return s == Solubility.Soluble ? solubleMultiplier : insolubleMultiplier;
    }
}