using UnityEngine;

// Only for testing A4: logs who used it and changes its colour.
// Delete it when the real interactables exist (B1).
public class TestInteractable : Interactable
{
    public bool exorcistCanUse = true;
    public bool handymanCanUse = true;
    public SpriteRenderer spriteRenderer;

    public override bool CanInteract(PlayerController player)
    {
        if (player.role == Role.Exorcist) return exorcistCanUse;
        if (player.role == Role.Handyman) return handymanCanUse;
        return false;
    }

    public override void Interact(PlayerController player)
    {
        Debug.Log(player.role + " used " + name);
        spriteRenderer.color = Random.ColorHSV();
    }
}