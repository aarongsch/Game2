using UnityEngine;

// What kind of item it is
public enum ItemKind { Material, HolyWater, Cross }

// Settings for one item: a material (wood, glass ...) or a bonus item.
// Create one with: right-click in the Project window > Create > Phantastic Fixers > Item
[CreateAssetMenu(fileName = "Item_", menuName = "Phantastic Fixers/Item")]
public class ItemData : ScriptableObject
{
    public string displayName;
    public ItemKind kind;
    public Sprite icon;
    // Bonus items only: the picture lying on the floor
    public Sprite dropSprite;

    [Header("Materials only")]
    // Key the exorcist presses to craft it (1 to 5). 0 = can't be crafted.
    public int craftKey;
    // Backpack charge it costs to craft
    public int chargeCost = 2;
}