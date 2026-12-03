using UnityEngine;

// Only for testing A4 and A5: logs who used it and changes its colour.
// With a minigame prefab set, it starts that minigame instead.
// Delete it when the real interactables exist (B1).
public class TestInteractable : Interactable
{
    public bool exorcistCanUse = true;
    public bool handymanCanUse = true;
    public SpriteRenderer spriteRenderer;
    public Minigame minigamePrefab;

    public override bool CanInteract(PlayerController player)
    {
        if (player.role == Role.Exorcist) return exorcistCanUse;
        if (player.role == Role.Handyman) return handymanCanUse;
        return false;
    }

    public override void Interact(PlayerController player)
    {
        Debug.Log(player.role + " used " + name);

        if (minigamePrefab != null)
        {
            player.StartMinigame(minigamePrefab, 0f, OnMinigameFinished);
        }
        else
        {
            spriteRenderer.color = Random.ColorHSV();
        }
    }

    void OnMinigameFinished(bool success)
    {
        Debug.Log(name + " minigame: " + (success ? "SUCCESS" : "FAIL"));

        if (success)
        {
            spriteRenderer.color = Color.green;
        }
        else
        {
            spriteRenderer.color = Color.red;
        }
    }
}