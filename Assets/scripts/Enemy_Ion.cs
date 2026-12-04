using UnityEngine;
using TMPro;

public class Enemy_Ion : MonoBehaviour
{
    [Tooltip("這個敵人的陽離子，用來查詢溶解度表")]
    public IonCation cation = IonCation.Mg;

    [Header("頭上標籤")]
    [Tooltip("留空時會自動尋找子物件中的 TMP 文字")]
    public TMP_Text ionLabel;

    [Tooltip("是否在化學式下方顯示英文名稱")]
    public bool showEnglishName = true;

    private void Awake()
    {
        UpdateLabel();
    }

    // 在 Inspector 改 Cation 時，標籤會立即更新
    private void OnValidate()
    {
        UpdateLabel();
    }

    public void UpdateLabel()
    {
        if (ionLabel == null)
            ionLabel = GetComponentInChildren<TMP_Text>(true);

        if (ionLabel == null) return;

        ionLabel.richText = true;
        ionLabel.text = showEnglishName
            ? $"{Formula(cation)}\n{EnglishName(cation)}"
            : Formula(cation);
    }

    private static string Formula(IonCation c)
    {
        return c switch
        {
            IonCation.H  => "H<sup>+</sup>",
            IonCation.Mg => "Mg<sup>2+</sup>",
            IonCation.Ca => "Ca<sup>2+</sup>",
            IonCation.Sr => "Sr<sup>2+</sup>",
            IonCation.Ba => "Ba<sup>2+</sup>",
            IonCation.Be => "Be<sup>2+</sup>",
            IonCation.Ag => "Ag<sup>+</sup>",
            IonCation.Pb => "Pb<sup>2+</sup>",
            IonCation.Hg => "Hg<sup>2+</sup>",
            IonCation.Cu => "Cu<sup>2+</sup>",
            IonCation.Tl => "Tl<sup>+</sup>",
            _            => c.ToString(),
        };
    }

    private static string EnglishName(IonCation c)
    {
        return c switch
        {
            IonCation.H  => "Hydrogen ion",
            IonCation.Mg => "Magnesium ion",
            IonCation.Ca => "Calcium ion",
            IonCation.Sr => "Strontium ion",
            IonCation.Ba => "Barium ion",
            IonCation.Be => "Beryllium ion",
            IonCation.Ag => "Silver ion",
            IonCation.Pb => "Lead(II) ion",
            IonCation.Hg => "Mercury(II) ion",
            IonCation.Cu => "Copper(II) ion",
            IonCation.Tl => "Thallium(I) ion",
            _            => c.ToString(),
        };
    }
}