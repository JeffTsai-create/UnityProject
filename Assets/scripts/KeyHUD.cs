using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyHUD : MonoBehaviour
{
    public PlayerKeys playerKeys;
    public TMP_Text keyNameText;
    public TMP_Text hintText;
    public Image keyIcon;

    private void Start()
    {
        if (playerKeys == null)
            playerKeys = FindAnyObjectByType<PlayerKeys>();

        if (playerKeys != null)
            playerKeys.onChanged += Refresh;

        Refresh();
    }

    private void OnDestroy()
    {
        if (playerKeys != null)
            playerKeys.onChanged -= Refresh;
    }

    private void Refresh()
    {
        if (playerKeys == null) return;

        KeyData key = playerKeys.Selected;
        int count = playerKeys.Keys.Count;

        if (keyNameText != null)
        {
            keyNameText.richText = true;
            keyNameText.text = key == null
                ? "No Key"
                : $"{PrecipitationRules.KeyFormula(key.ion)}  {key.keyName}";
        }

        if (hintText != null)
            hintText.text = count == 0
                ? ""
                : $"{playerKeys.SelectedIndex + 1}/{count}   [F] Switch   [G] Open";

        if (keyIcon != null)
        {
            keyIcon.enabled = key != null && key.icon != null;
            keyIcon.sprite = key != null ? key.icon : null;
        }
    }
}