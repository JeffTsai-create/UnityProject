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
        [TextArea] public string note;
    }

    [Header("溶解度資料")]
    public List<Entry> entries = new List<Entry>();

    [Header("傷害倍率")]
    public float solubleMultiplier = 2.5f;     // 易溶：溶解，大傷害
    public float insolubleMultiplier = 0.5f;   // 難溶：溶不掉，小傷害

    private Dictionary<(IonCation, IonAnion), Entry> lookup;

    private void OnEnable() => BuildLookup();

    private void BuildLookup()
    {
        lookup = new Dictionary<(IonCation, IonAnion), Entry>();
        foreach (var e in entries)
        {
            var key = (e.cation, e.anion);
            if (!lookup.ContainsKey(key)) lookup.Add(key, e);
            else Debug.LogWarning($"溶解度表重複：{e.cation}-{e.anion}");
        }
    }

    /// <summary>表中沒有的組合，預設視為難溶。</summary>
    public Solubility GetSolubility(IonCation cation, IonAnion anion)
    {
        if (lookup == null) BuildLookup();
        return lookup.TryGetValue((cation, anion), out var e) ? e.solubility : Solubility.Insoluble;
    }

    public float GetMultiplier(Solubility s)
    {
        return s == Solubility.Soluble ? solubleMultiplier : insolubleMultiplier;
    }
}