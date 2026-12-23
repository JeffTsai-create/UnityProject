using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [Tooltip("顯示數字的文字元件，留空會自動尋找子物件")]
    public TMP_Text text;

    [Header("一般傷害")]
    [Tooltip("存活時間（秒）")]
    public float lifetime = 0.8f;
    [Tooltip("往上飄的速度")]
    public float riseSpeed = 1.2f;
    [Tooltip("在存活時間的這個比例之後開始淡出")]
    [Range(0f, 1f)] public float fadeStartRatio = 0.5f;

    [Header("暴擊效果")]
    [Tooltip("暴擊時的放大倍率（相對於一般字體）")]
    public float critScale = 1.6f;
    [Tooltip("暴擊時的額外文字")]
    public string critSuffix = "!";
    [Tooltip("彈跳動畫的持續時間（秒）")]
    public float punchDuration = 0.15f;

    private float timer;
    private Color baseColor = Color.white;
    private Vector3 baseScale;
    private float punchTimer;
    private bool isCrit;

    private void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<TMP_Text>(true);
        baseScale = transform.localScale;
    }

    /// <summary>由 Player_Combat 生成後呼叫（敵人傷害，顯示 -數字）</summary>
    public void Setup(int damage, Color color, bool crit = false)
    {
        string content = crit ? $"-{damage}{critSuffix}" : $"-{damage}";
        SetupText(content, color, crit);
    }

    /// <summary>顯示任意文字，例如 MISS、+3</summary>
    public void SetupText(string content, Color color, bool crit = false)
    {
        if (text == null) text = GetComponentInChildren<TMP_Text>(true);

        isCrit = crit;
        baseColor = color;

        if (text != null)
        {
            text.text = content;
            text.color = baseColor;
            text.fontStyle = crit ? FontStyles.Bold : FontStyles.Normal;
        }

        if (crit)
        {
            // 暴擊：放大並開始彈跳
            transform.localScale = baseScale * critScale;
            punchTimer = punchDuration;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // 往上飄
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        // 暴擊彈跳：先放大再回到正常大小
        if (isCrit && punchTimer > 0f)
        {
            punchTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(punchTimer / punchDuration);
            float bounce = 1f + Mathf.Sin(t * Mathf.PI) * 0.3f;
            transform.localScale = baseScale * critScale * bounce;
        }

        // 後半段逐漸淡出
        if (text != null)
        {
            float fadeStart = lifetime * fadeStartRatio;
            float alpha = timer <= fadeStart
                ? 1f
                : Mathf.Lerp(1f, 0f, (timer - fadeStart) / (lifetime - fadeStart));

            Color c = baseColor;
            c.a = alpha;
            text.color = c;
        }

        if (timer >= lifetime)
            Destroy(gameObject);
    }
}