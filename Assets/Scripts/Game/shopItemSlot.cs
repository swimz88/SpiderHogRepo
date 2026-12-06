using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class shopItemSlot : MonoBehaviour
{
    [Header("UI References")]
    public Image rarityFrame;
    public Image rarityLabel;

    public TMP_Text itemName;
    public TMP_Text itemDescription;

    public Button buyButton;
    public TMP_Text buyButtonText;
    public Image itemIcon;

    [Header("Rarity Frames")]
    public Sprite commonFrame;
    public Sprite rareFrame;
    public Sprite legendaryFrame;

    [Header("Rarity Labels")]
    public Sprite commonLabel;
    public Sprite rareLabel;
    public Sprite legendaryLabel;

    public void DisplayUpgrade(UpgradeData upgrade, UnityAction purchaseAction)
    {
        if (upgrade == null)
        {
            buyButton.onClick.RemoveAllListeners();
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        // Display the upgrade icon.
        if (itemIcon != null)
        {
            itemIcon.sprite = upgrade.icon;
            itemIcon.enabled = upgrade.icon != null;
        }

        itemName.text = upgrade.upgradeName;
        itemDescription.text = upgrade.description;

        buyButtonText.text = upgrade.price + "G";

        buyButton.interactable = true;

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(purchaseAction);

        UpdateRarity(upgrade.rarity);
    }

    void UpdateRarity(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Common:
                rarityFrame.sprite = commonFrame;
                rarityLabel.sprite = commonLabel;
                break;

            case UpgradeRarity.Rare:
                rarityFrame.sprite = rareFrame;
                rarityLabel.sprite = rareLabel;
                break;

            case UpgradeRarity.Legendary:
                rarityFrame.sprite = legendaryFrame;
                rarityLabel.sprite = legendaryLabel;
                break;
        }
    }

    public void DisplaySoldOut()
    {
        gameObject.SetActive(true);

        buyButton.onClick.RemoveAllListeners();

        buyButton.interactable = false;
        buyButtonText.text = "SOLD OUT";
    }
}