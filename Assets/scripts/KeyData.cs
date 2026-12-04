using UnityEngine;

public enum KeyIon { Hg2, Cu1, Pb2, Ag1, Tl1, Ca2, Sr2, Ba2 }

[CreateAssetMenu(menuName = "Game/Key")]
public class KeyData : ScriptableObject
{
    [Tooltip("鑰匙名稱，HUD 顯示用，可隨意修改")]
    public string keyName = "Silver Key";

    [Tooltip("這把鑰匙的陽離子")]
    public KeyIon ion = KeyIon.Ag1;

    [Tooltip("撿起時的圖示，所有鑰匙可共用同一張")]
    public Sprite icon;
}