using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class upgradeSlotUI : MonoBehaviour
{
    [Header("UI References")]
    public Image upgradeIcon;
    public TMP_Text stackText;

    public void UpdateSlot(UpgradeData upgrade, int stacks)
    {
        if (upgrade == null || stacks <= 0)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        if (upgradeIcon != null)
        {
            upgradeIcon.sprite = upgrade.icon;
            upgradeIcon.enabled = upgrade.icon != null;
        }

        if (stackText != null)
        {
            stackText.text = stacks.ToString();
        }
    }
}