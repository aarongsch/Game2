using UnityEngine;
using UnityEngine.UI;
using TMPro;

// One slot in the HUD: shows an item and how many the team has.
// Materials also show their craft key and charge cost.
// Only reads values, never changes them.
public class ItemSlot : MonoBehaviour
{
    public ItemData item;

    [Header("Parts")]
    public Image icon;
    // Placeholder: the item's name, hidden once the item has an icon
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI countText;
    // Only for materials. Hidden for bonus items (craft key 0).
    public TextMeshProUGUI keyText;
    public TextMeshProUGUI costText;
    // Makes the whole slot see-through while the team has none
    public CanvasGroup canvasGroup;

    [Header("Look")]
    // How see-through the slot is with 0 items (1 = not at all)
    public float emptyAlpha = 0.4f;
    public Color costColor = new Color(0.5f, 0.8f, 1f);
    // Cost colour when the backpack has too little charge
    public Color tooExpensiveColor = new Color(1f, 0.3f, 0.3f);

    void Start()
    {
        // The icon, or the name while there is no icon yet
        bool hasIcon = item.icon != null;
        icon.sprite = item.icon;
        icon.enabled = hasIcon;
        nameText.gameObject.SetActive(!hasIcon);
        nameText.text = item.displayName;

        // Key and cost only for items the exorcist can craft
        bool canCraft = item.craftKey > 0;
        keyText.gameObject.SetActive(canCraft);
        costText.gameObject.SetActive(canCraft);
        keyText.text = item.craftKey.ToString();
        costText.text = item.chargeCost.ToString();
    }

    void Update()
    {
        int count = Inventory.Instance.GetCount(item);
        countText.text = count.ToString();

        // See-through while the team has none
        if (count > 0) canvasGroup.alpha = 1f;
        else canvasGroup.alpha = emptyAlpha;

        // Red cost when the backpack can't pay for it
        if (item.craftKey > 0)
        {
            if (Backpack.Instance.Charge >= item.chargeCost) costText.color = costColor;
            else costText.color = tooExpensiveColor;
        }
    }
}