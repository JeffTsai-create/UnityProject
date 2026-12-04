using UnityEngine;

[CreateAssetMenu(menuName = "Game/Sword")]
public class SwordData : ScriptableObject
{
    [Tooltip("唯一ID，存檔用，不可重複")]
    public string swordId;

    [Tooltip("劍的名稱，給學生看")]
    public string swordName = "劍";

    [Tooltip("這把劍的陰離子，用來計算溶解傷害")]
    public IonAnion anion = IonAnion.F;

    [Header("戰鬥數值")]
    [Tooltip("基礎傷害，溶解倍率會乘在這個數字上")]
    public int damage = 4;

    [Tooltip("攻擊冷卻時間（秒），數字越小攻擊越快")]
    public float cooldown = 1f;

    [Header("外觀與動畫")]
    public Sprite playerSprite;
    public Sprite icon;
    [Tooltip("這把劍的揮劍動畫，會替換 Player_Combat 的攻擊動畫")]
    public AnimationClip swingClip;
}