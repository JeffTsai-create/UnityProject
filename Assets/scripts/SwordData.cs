using UnityEngine;

[CreateAssetMenu(menuName = "Game/Sword")]
public class SwordData : ScriptableObject
{
    [Tooltip("唯一ID，存檔用，不可重複，例如 F_SWORD")]
    public string swordId;

    [Tooltip("劍的名稱，給學生看")]
    public string swordName = "劍";

    [Tooltip("這把劍的陰離子，用來計算溶解傷害與鑰匙判定")]
    public IonAnion anion = IonAnion.F;

    [Header("外觀與動畫")]
    [Tooltip("目前可不填，角色外觀由動畫決定")]
    public Sprite playerSprite;

    [Tooltip("撿劍物件與之後的 UI 使用的圖示")]
    public Sprite icon;

    [Tooltip("這把劍的揮劍動畫，會替換 Player_Combat 的攻擊動畫")]
    public AnimationClip swingClip;
}