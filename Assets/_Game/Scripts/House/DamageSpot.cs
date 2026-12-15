using UnityEngine;
using TMPro;

// A fixed spot in the house that can break (wall hole, window ...).
// While broken it drains the house. The handyman repairs it with
// the right material and a minigame.
// Put the object's pivot on the floor line, so it finds its floor.
public class DamageSpot : Interactable
{
    // What kind of damage this spot gets
    public DamageData data;

    [Header("Parts")]
    // Picture of the damage, only shown while broken
    public GameObject brokenVisual;
    // Bubble with the needed material, only shown while broken
    public GameObject bubble;
    // Shows the material's icon (stays empty until the art is in)
    public SpriteRenderer bubbleIcon;
    // Placeholder: the material's name, hidden once the material has an icon
    public TextMeshPro bubbleText;

    [Header("Sounds")]
    public AudioClip repairSound;
    // Played when the repair minigame was lost
    public AudioClip failSound;
    // Played when the handyman doesn't have the material
    public AudioClip missingSound;

    public bool IsBroken { get; private set; }

    // True while the handyman plays the repair minigame
    bool isRepairing;

    void Start()
    {
        // Fill the bubble: the material's icon, or its name while there is no icon yet
        ItemData material = data.requiredMaterial;
        bool hasIcon = material != null && material.icon != null;

        if (bubbleIcon != null && hasIcon)
        {
            bubbleIcon.sprite = material.icon;
        }

        if (bubbleText != null)
        {
            bubbleText.gameObject.SetActive(!hasIcon);
            if (material != null) bubbleText.text = material.displayName;
            else bubbleText.text = "!";
        }

        ShowBroken(false);
    }

    void Update()
    {
        // A broken spot drains the house a little every frame
        if (IsBroken)
        {
            GameManager.Instance.DamageHouse(data.drainPerSecond * Time.deltaTime);
        }
    }

    // Called by the DamageManager (and later by lights out)
    public void Break()
    {
        if (IsBroken) return;

        IsBroken = true;
        ShowBroken(true);
        AudioManager.Instance.PlaySFX(data.breakSound);
    }

    // Only the handyman, only while broken, only once at a time
    public override bool CanInteract(PlayerController player)
    {
        return IsBroken && !isRepairing && player.role == Role.Handyman;
    }

    public override void Interact(PlayerController player)
    {
        // No material? Then no minigame.
        ItemData material = data.requiredMaterial;
        if (material != null && Inventory.Instance.GetCount(material) <= 0)
        {
            AudioManager.Instance.PlaySFX(missingSound);
            Debug.Log("Missing material: " + material.displayName);
            return;
        }

        isRepairing = true;
        player.StartMinigame(data.minigamePrefab, 0f, OnRepairFinished);
    }

    void OnRepairFinished(bool success)
    {
        isRepairing = false;

        if (success)
        {
            // Fixed: use up the material
            if (data.requiredMaterial != null) Inventory.Instance.Remove(data.requiredMaterial);
            IsBroken = false;
            ShowBroken(false);
            AudioManager.Instance.PlaySFX(repairSound);
        }
        else
        {
            // Failed: the material is kept, the house loses a fixed amount
            GameManager.Instance.DamageHouse(data.failPenalty);
            AudioManager.Instance.PlaySFX(failSound);
        }
    }

    void ShowBroken(bool broken)
    {
        if (brokenVisual != null) brokenVisual.SetActive(broken);
        if (bubble != null) bubble.SetActive(broken);
    }
}