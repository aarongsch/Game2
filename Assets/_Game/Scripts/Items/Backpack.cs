using UnityEngine;
using UnityEngine.InputSystem;

// The exorcist's backpack: holds charge and turns it into materials with keys 1-5.
public class Backpack : MonoBehaviour
{
    public static Backpack Instance { get; private set; }

    // The 5 materials. Each one knows its own craft key (1-5).
    public ItemData[] materials;

    [Header("Sounds")]
    public AudioClip craftSound;
    public AudioClip failSound;

    public int Charge { get; private set; }

    public int MaxCharge
    {
        get { return GameManager.Instance.night.maxCharge; }
    }

    // Keys 1 to 5 above the letters
    Key[] craftKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5 };

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Charge = GameManager.Instance.night.startCharge;
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;
        if (Keyboard.current == null) return;

        for (int i = 0; i < craftKeys.Length; i++)
        {
            if (Keyboard.current[craftKeys[i]].wasPressedThisFrame)
            {
                Craft(i + 1);
            }
        }
    }

    // Adds charge, but never more than the max
    public void AddCharge(int amount)
    {
        Charge = Mathf.Clamp(Charge + amount, 0, MaxCharge);
    }

    // Crafts the material with this craft key. Returns true if it worked.
    public bool Craft(int craftKey)
    {
        ItemData item = FindMaterial(craftKey);
        if (item == null) return false;

        // Not enough charge, or the team already has the max
        if (Charge < item.chargeCost || Inventory.Instance.IsFull(item))
        {
            AudioManager.Instance.PlaySFX(failSound);
            return false;
        }

        Charge -= item.chargeCost;
        Inventory.Instance.Add(item);
        AudioManager.Instance.PlaySFX(craftSound);
        return true;
    }

    ItemData FindMaterial(int craftKey)
    {
        foreach (ItemData item in materials)
        {
            if (item != null && item.craftKey == craftKey) return item;
        }
        return null;
    }
}