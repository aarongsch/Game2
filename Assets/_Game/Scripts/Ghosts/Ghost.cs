using UnityEngine;

// One ghost. It stays at its spawn point until it is exorcised,
// and breaks something every few seconds.
// The exorcist removes it with E and the ghost's minigame.
// A Possessor that wins flies into the handyman and stays there until exorcised.
public class Ghost : Interactable
{
    public SpriteRenderer spriteRenderer;

    // Seconds the Possessor needs to fly into the handyman
    public float flyTime = 1.2f;
    // Seconds the Wrecker looks angry after it broke something
    public float angryTime = 1f;

    [Header("Sounds")]
    public AudioClip exorcisedSound;
    public AudioClip failSound;
    public AudioClip possessSound;

    // The ghost's type and values, set by the spawner
    public GhostData Data { get; private set; }

    // True while this ghost is inside the handyman
    public bool IsPossessing
    {
        get { return possessedPlayer != null; }
    }

    GhostSpawnPoint spawnPoint;
    // The handyman this ghost is inside, or null
    PlayerController possessedPlayer;
    // The handyman this ghost is flying to, or null
    PlayerController flyTarget;
    Vector3 flyStart;
    float flyTimer;
    // Seconds until the next break
    float breakTimer;
    // Seconds until the normal sprite comes back
    float angryTimer;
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

        spriteRenderer.color = Color.white;
        ShowAtSpawnPoint();
    }

    // A fixed place shows its own pictures, a free place shows the ghost's sprite
    void ShowAtSpawnPoint()
    {
        spawnPoint.ShowArt(true);
        spriteRenderer.sprite = Data.sprite;
        spriteRenderer.enabled = spawnPoint.art == null;
    }

    void Update()
    {
        if (retryTimer > 0f) retryTimer -= Time.deltaTime;

        // Angry long enough: back to the normal sprite
        if (angryTimer > 0f)
        {
            angryTimer -= Time.deltaTime;
            if (angryTimer <= 0f) spriteRenderer.sprite = Data.sprite;
        }

        // Inside the handyman: follow him, don't break anything
        if (IsPossessing)
        {
            transform.position = possessedPlayer.transform.position;
            return;
        }

        // On the way to the handyman
        if (flyTarget != null)
        {
            Fly();
            return;
        }

        // No breaking while being exorcised
        if (isBeingExorcised) return;

        // In the dark ghosts break things faster
        float interval = GameManager.Instance.night.breakInterval;
        if (IsDark()) interval = GameManager.Instance.night.breakIntervalDark;

        // When it gets dark, a long wait gets cut short
        if (breakTimer > interval) breakTimer = interval;

        breakTimer -= Time.deltaTime;
        if (breakTimer <= 0f)
        {
            DamageManager.Instance.BreakSomething(GetFloor());
            breakTimer = interval;
            ShowAngry();
        }
    }

    void ShowAngry()
    {
        if (Data.angrySprite == null) return;

        spriteRenderer.sprite = Data.angrySprite;
        angryTimer = angryTime;
    }

    // Inside the handyman the ghost is on his floor, not on its old one
    public override Floor GetFloor()
    {
        if (IsPossessing) return possessedPlayer.CurrentFloor;
        return base.GetFloor();
    }

    // Only the exorcist, not during the minigame, not right after a failure.
    // In the dark only freeing the handyman works.
    public override bool CanInteract(PlayerController player)
    {
        // Not while it flies to the handyman
        if (flyTarget != null) return false;

        if (IsDark() && !IsPossessing) return false;

        return player.role == Role.Exorcist && !isBeingExorcised && retryTimer <= 0f;
    }

    public override void Interact(PlayerController player)
    {
        isBeingExorcised = true;

        // Holy water: more time for this exorcism
        float extraTime = 0f;
        if (Inventory.Instance.UseBonus(ItemKind.HolyWater))
        {
            extraTime = GameManager.Instance.night.holyWaterExtraTime;
            Debug.Log("Holy water used: +" + extraTime + " s");
        }

        player.StartMinigame(Data.minigamePrefab, extraTime, OnExorcismFinished);
    }

    void OnExorcismFinished(bool success)
    {
        isBeingExorcised = false;

        if (success)
        {
            // Sucked into the backpack: charge for the exorcist
            Backpack.Instance.AddCharge(GameManager.Instance.night.chargePerExorcism);
            AudioManager.Instance.PlaySFX(exorcisedSound);

            // Free the handyman, or free the room
            if (IsPossessing) possessedPlayer.SetPossessed(false);
            FreeSpawnPoint();

            Destroy(gameObject);
        }
        else
        {
            AudioManager.Instance.PlaySFX(failSound);
            retryTimer = GameManager.Instance.night.retryPause;

            // Inside the handyman a failure only means: try again
            if (IsPossessing) return;

            // A cross blocks the effect once
            if (Inventory.Instance.UseBonus(ItemKind.Cross))
            {
                Debug.Log("Cross used: the failure has no effect");
                return;
            }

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
            ShowAngry();
        }
        else if (Data.type == GhostType.Thief)
        {
            int stolen = Inventory.Instance.RemoveRandom(Data.effectAmount);
            Debug.Log("Thief stole " + stolen + " items");
        }
        else if (Data.type == GhostType.Possessor)
        {
            PlayerController handyman = FindHandyman();

            // Only one possession at a time
            if (handyman != null && !handyman.IsPossessed) StartFlying(handyman);
        }
    }

    void StartFlying(PlayerController handyman)
    {
        flyTarget = handyman;
        flyStart = transform.position;
        flyTimer = 0f;

        // Leave the place: now only the small flying ghost is visible
        spawnPoint.ShowArt(false);
        spriteRenderer.sprite = Data.flySprite;
        spriteRenderer.enabled = true;
    }

    // Moves towards the handyman, slow at first, then faster
    void Fly()
    {
        flyTimer += Time.deltaTime;

        // 0 = start, 1 = arrived
        float t = Mathf.Clamp01(flyTimer / flyTime);
        transform.position = Vector3.Lerp(flyStart, flyTarget.transform.position, t * t);

        if (t < 1f) return;

        PlayerController handyman = flyTarget;
        flyTarget = null;

        // Another ghost was faster: go back to the room
        if (handyman.IsPossessed)
        {
            transform.position = flyStart;
            ShowAtSpawnPoint();
        }
        else
        {
            Possess(handyman);
        }
    }

    // Flies into the handyman: he can't move, his repair fails, the room is free again
    void Possess(PlayerController handyman)
    {
        possessedPlayer = handyman;
        handyman.SetPossessed(true);

        // The ghost is inside him now
        spriteRenderer.enabled = false;

        FreeSpawnPoint();
        AudioManager.Instance.PlaySFX(possessSound);
    }

    // Another ghost can appear at this place again
    void FreeSpawnPoint()
    {
        if (spawnPoint == null) return;

        spawnPoint.ShowArt(false);
        spawnPoint.CurrentGhost = null;
        spawnPoint = null;
    }

    PlayerController FindHandyman()
    {
        PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        foreach (PlayerController player in players)
        {
            if (player.role == Role.Handyman) return player;
        }
        return null;
    }

    bool IsDark()
    {
        return LightsOutManager.Instance != null && LightsOutManager.Instance.IsDark;
    }
}