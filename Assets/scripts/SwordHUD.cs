using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SwordHUD : MonoBehaviour
{
    [Tooltip("留空時會自動尋找場景中的 SwordInventory")]
    public SwordInventory inventory;

    [Header("UI 元件")]
    public Image swordIcon;
    public TMP_Text swordNameText;
    public TMP_Text anionText;

    private void OnEnable()
    {
        if (inventory != null) inventory.onSwordEquipped += Refresh;
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.onSwordEquipped -= Refresh;
    }

    private void Start()
    {
        if (inventory == null)
            inventory = FindFirstObjectByType<SwordInventory>();

        // 若劍在 HUD 訂閱事件之前已經裝備，這裡補更新一次
        if (inventory != null && inventory.CurrentSword != null)
            Refresh(inventory.CurrentSword);
    }

    private void Refresh(SwordData sword)
    {
        if (sword == null)
        {
            if (swordIcon != null) swordIcon.enabled = false;
            if (swordNameText != null) swordNameText.text = "No Sword";
            if (anionText != null) anionText.text = "";
            return;
        }

        if (swordIcon != null)
        {
            swordIcon.enabled = sword.icon != null;
            swordIcon.sprite = sword.icon;
        }

        if (swordNameText != null)
            swordNameText.text = sword.swordName;

        if (anionText != null)
            anionText.text = $"Anion: {AnionToFormula(sword.anion)}";
    }

    /// <summary>把列舉轉成學生看得懂的化學式</summary>
    private string AnionToFormula(IonAnion anion)
    {
        switch (anion)
        {
            case IonAnion.S2:   return "S<sup>2-</sup>";
            case IonAnion.OH:   return "OH<sup>-</sup>";
            case IonAnion.F:    return " ";
            case IonAnion.C2O4: return " ";
            default:            return anion.ToString();
        }
    }
}
