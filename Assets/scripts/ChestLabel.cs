using UnityEngine;
using TMPro;

public class ChestLabel : MonoBehaviour
{
    [Tooltip("拖入掛有 Chest 的寶箱（沒指定會自動尋找父物件）")]
    public Chest chest;

    [Tooltip("顯示文字的 TextMeshPro（3D）元件，通常是寶箱的子物件")]
    public TMP_Text label;

    void Awake()
    {
        if (chest == null)
            chest = GetComponentInParent<Chest>();

        if (label == null)
            label = GetComponentInChildren<TMP_Text>(true);
    }

    void Start()
    {
        UpdateLabel();
    }

    /// <summary>依照寶箱的陰離子更新文字</summary>
    public void UpdateLabel()
    {
        if (chest == null || label == null) return;

        string code = chest.chestAnion.ToString();
        label.text = $"{EnglishName(code)}\n({code})";
    }

    /// <summary>陰離子的英文名稱，對應不到時只顯示代號</summary>
    private static string EnglishName(string code)
    {
        switch (code)
        {
            case "Cl":   return "Chloride";
            case "Br":   return "Bromide";
            case "I":    return "Iodide";
            case "OH":   return "Hydroxide";
            case "SO4":  return "Sulfate";
            case "CrO4": return "Chromate";
            case "CO3":  return "Carbonate";
            case "PO4":  return "Phosphate";
            default:     return "Anion";
        }
    }
}