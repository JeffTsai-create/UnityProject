using UnityEngine;

public class Enemy_Ion : MonoBehaviour
{
    [Tooltip("這個敵人的陽離子，用來查詢溶解度表")]
    public IonCation cation = IonCation.Mg;
}