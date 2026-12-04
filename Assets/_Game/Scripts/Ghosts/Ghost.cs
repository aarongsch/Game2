using UnityEngine;

// One ghost. It stays at its spawn point until it is exorcised,
// and breaks something every few seconds.
// The exorcist removes it with E and the ghost's minigame.
public class Ghost : Interactable
{
    public SpriteRenderer spriteRenderer;

    [Header("Sounds")]
    public AudioClip exorcisedSound;
    public AudioClip failSound;

    // The ghost's type and values, set by the spawner
    public GhostData Data { get; private set; }

    GhostSpawnPoint spawnPoint;
    // Seconds until the next break
    float breakTimer;
    // Seconds until the exorcist may try again after a failure
    float retryTimer;
    // True while the exorcist plays the minigame
    bool isBeingExorcised;

    // Called by the spawner right after the ghost is created
    public void Setup(GhostData ghostData, GhostSpawnPoint point)
    {
        Data = ghostData;
        spawnPoint = point;
        breakTimer = GameManager.Instance.night.breakInterval;

        if (Data.sprite != null) spriteRenderer.sprite = Data.sprite;
        else spriteRenderer.color = PlaceholderColor();
    }

    void Update()
    {
        if (retryTimer > 0f) retryTimer -= Time.deltaTime;

        // No breaking while being exorcised
        if (isBeingExorcised) return;

        breakTimer -= Time.deltaTime;
        if (breakTimer <= 0f)
        {
            DamageManager.Instance.BreakSomething(GetFloor());
            breakTimer = GameManager.Instance.night.breakInterval;
        }
    }

    // Only the exorcist, not during the minigame, not right after a failure
    public override bool CanInteract(PlayerController player)
    {
        return player.role == Role.Exorcist && !isBeingExorcised && retryTimer <= 0f;
    }

    public override void Interact(PlayerController player)
    {
        isBeingExorcised = true;
        player.StartMinigame(Data.minigamePrefab, 0f, OnExorcismFinished);
    }

    void OnExorcismFinished(bool success)
    {
        isBeingExorcised = false;

        if (success)
        {
            // Sucked into the backpack: charge for the exorcist, the room is free again
            Backpack.Instance.AddCharge(GameManager.Instance.night.chargePerExorcism);
            AudioManager.Instance.PlaySFX(exorcisedSound);
            if (spawnPoint != null) spawnPoint.CurrentGhost = null;
            Destroy(gameObject);
        }
        else
        {
            // The ghost stays and does its effect
            AudioManager.Instance.PlaySFX(failSound);
            retryTimer = GameManager.Instance.night.retryPause;
            DoFailEffect();
        }
    }

    void DoFailEffect()
    {
        if (Data.type == GhostType.Wrecker)
        {
            for (int i = 0; i < Data.effectAmount; i++)
            {
                DamageManager.Instance.BreakSomething(GetFloor());
            }
        }
        else if (Data.type == GhostType.Thief)
        {
            int stolen = Inventory.Instance.RemoveRandom(Data.effectAmount);
            Debug.Log("Thief stole " + stolen + " items");
        }
        else if (Data.type == GhostType.Possessor)
        {
            Debug.Log("Possessor: possession comes in B3");
        }
    }

    // Placeholder colours until the ghost art arrives
    Color PlaceholderColor()
    {
        if (Data.type == GhostType.Wrecker) return new Color(1f, 0.3f, 0.3f, 0.8f);
        if (Data.type == GhostType.Thief) return new Color(1f, 0.9f, 0.2f, 0.8f);
        return new Color(0.3f, 0.9f, 1f, 0.8f);
    }
}