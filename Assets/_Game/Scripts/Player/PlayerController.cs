using UnityEngine;

// The two playable characters
public enum Role { Exorcist, Handyman }

// Moves one player: walk left and right on the current floor,
// use the stairs with Up and Down, and face the walking direction.
[RequireComponent(typeof(PlayerKeys))]
public class PlayerController : MonoBehaviour
{
    public Role role;

    [Header("Movement")]
    public float moveSpeed = 4f;
    public Floor startFloor;
    // How fast the player walks on the stairs
    public float climbSpeed = 3f;

    [Header("References")]
    // The sprite that turns left and right (on the Visual child)
    public SpriteRenderer spriteRenderer;
    // Empty child above the head where minigames appear (used in A5)
    public Transform minigameAnchor;
    // Shown while possessed. Only the handyman has one.
    public Sprite possessedSprite;


    [Header("Minigame position")]
    // Space one minigame needs (units), with a small gap
    public float minigameWidth = 2.5f;
    public float minigameHeight = 1.2f;
    // A minigame's centre never goes further left or right than this
    public float maxMinigameX = 8.3f;

    // Other scripts can read these, but only this script changes them
    public PlayerKeys Keys { get; private set; }
    public Floor CurrentFloor { get; private set; }
    public bool IsBusy { get; private set; }       // playing a minigame (comes in A5)
    public bool IsPossessed { get; private set; }  // possessed by a ghost, set by the Possessor
    
    // All staircases in the scene
    Staircase[] staircases;
    // Walking on the stairs: first to the start of the stairs, then along them to the end
    bool isClimbing;
    bool reachedStairsStart;
    Vector3 stairsStart;
    Vector3 stairsEnd;
    Floor stairsTargetFloor;

    // The minigame this player plays right now, and who wants the result
    Minigame currentMinigame;
    System.Action<bool> minigameFinished;

    // The other player, so two minigames don't cover each other
    PlayerController otherPlayer;
    
    // The sprite when not possessed
    Sprite normalSprite;

    void Awake()
    {
        Keys = GetComponent<PlayerKeys>();
        normalSprite = spriteRenderer.sprite;
    }

    void Start()
    {
        staircases = FindObjectsByType<Staircase>(FindObjectsSortMode.None);
        CurrentFloor = startFloor;

        foreach (PlayerController player in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
        {
            if (player != this) otherPlayer = player;
        }

        // Put the feet on the start floor
        SetPosition(transform.position.x);
    }

    void Update()
    {
        // No moving while paused or after the night is over
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        // On the stairs: keep walking until the end, even when possessed,
        // so nobody gets stuck halfway
        if (isClimbing)
        {
            Climb();
            return;
        }

        // No moving while playing a minigame or while possessed
        if (IsBusy || IsPossessed) return;

        Walk();
        UseStairs();

        // Just stepped on the stairs: no interacting anymore
        if (isClimbing) return;

        TryInteract();
    }

    void Walk()
    {
        float direction = 0f;
        if (Keys.IsHeld(Direction.Left)) direction -= 1f;
        if (Keys.IsHeld(Direction.Right)) direction += 1f;

        // Move, but stay inside the walk limits of this floor
        float newX = transform.position.x + direction * moveSpeed * Time.deltaTime;
        newX = Mathf.Clamp(newX, CurrentFloor.leftLimit, CurrentFloor.rightLimit);
        SetPosition(newX);

        // Face the walking direction (the art looks right by default)
        if (direction < 0f) spriteRenderer.flipX = true;
        if (direction > 0f) spriteRenderer.flipX = false;
    }

    void UseStairs()
    {
        Direction pressed = Keys.GetPressedDirection();
        if (pressed != Direction.Up && pressed != Direction.Down) return;

        float x = transform.position.x;

        foreach (Staircase stairs in staircases)
        {
            // Up: we stand at the bottom end of these stairs
            if (pressed == Direction.Up && stairs.lowerFloor == CurrentFloor)
            {
                if (Mathf.Abs(x - stairs.bottomPoint.position.x) <= stairs.useDistance)
                {
                    StartClimbing(stairs.bottomPoint.position, stairs.topPoint.position, stairs.upperFloor);
                    return;
                }
            }

            // Down: we stand at the top end of these stairs
            if (pressed == Direction.Down && stairs.upperFloor == CurrentFloor)
            {
                if (Mathf.Abs(x - stairs.topPoint.position.x) <= stairs.useDistance)
                {
                    StartClimbing(stairs.topPoint.position, stairs.bottomPoint.position, stairs.lowerFloor);
                    return;
                }
            }
        }
    }

    // Starts walking along the stairs, from start to end
    void StartClimbing(Vector3 start, Vector3 end, Floor targetFloor)
    {
        isClimbing = true;
        reachedStairsStart = false;
        stairsStart = start;
        stairsEnd = end;
        stairsTargetFloor = targetFloor;
    }

    // Moves a bit along the stairs every frame
    void Climb()
    {
        // First walk to the start of the stairs, then to the end
        Vector3 target = stairsStart;
        if (reachedStairsStart) target = stairsEnd;

        // Face the walking direction (on a ladder X stays the same, so nothing changes)
        if (target.x < transform.position.x) spriteRenderer.flipX = true;
        if (target.x > transform.position.x) spriteRenderer.flipX = false;

        transform.position = Vector3.MoveTowards(transform.position, target, climbSpeed * Time.deltaTime);

        // Not there yet
        if (transform.position != target) return;

        if (!reachedStairsStart)
        {
            reachedStairsStart = true;
        }
        else
        {
            // Arrived: now we are on the new floor
            isClimbing = false;
            CurrentFloor = stairsTargetFloor;
            SetPosition(stairsEnd.x);
        }
    }

    void TryInteract()
    {
        if (!Keys.InteractPressed()) return;

        Interactable nearest = FindNearestInteractable();
        if (nearest != null)
        {
            nearest.Interact(this);
        }
    }

    // The nearest interactable on this floor that is in range
    // and that this player may use right now, or null
    public Interactable FindNearestInteractable()
    {
        Interactable[] all = FindObjectsByType<Interactable>(FindObjectsSortMode.None);
        Interactable nearest = null;
        float nearestDistance = float.MaxValue;
        float x = transform.position.x;

        foreach (Interactable item in all)
        {
            if (!item.enabled) continue;
            if (item.GetFloor() != CurrentFloor) continue;

            float distance = Mathf.Abs(item.transform.position.x - x);
            if (distance > item.interactRange) continue;
            if (!item.CanInteract(this)) continue;

            if (distance < nearestDistance)
            {
                nearest = item;
                nearestDistance = distance;
            }
        }
        return nearest;
    }

    // Shows a minigame above the head. The player can't move until it ends.
    // onFinished gets true (won) or false (lost).
    public void StartMinigame(Minigame prefab, float extraTime, System.Action<bool> onFinished)
    {
        if (IsBusy) return;

        IsBusy = true;
        minigameFinished = onFinished;
        currentMinigame = Instantiate(prefab, minigameAnchor);
        PlaceMinigame();
        currentMinigame.StartMinigame(Keys, extraTime, OnMinigameFinished);
    }

    // Keeps the minigame on the screen and next to the other player's minigame
    void PlaceMinigame()
    {
        Vector3 position = currentMinigame.transform.position;
        position.x = Mathf.Clamp(position.x, -maxMinigameX, maxMinigameX);

        if (otherPlayer != null && otherPlayer.currentMinigame != null)
        {
            Vector3 other = otherPlayer.currentMinigame.transform.position;
            bool overlapsX = Mathf.Abs(position.x - other.x) < minigameWidth;
            bool overlapsY = Mathf.Abs(position.y - other.y) < minigameHeight;

            if (overlapsX && overlapsY)
            {
                float left = other.x - minigameWidth;
                float right = other.x + minigameWidth;

                // Go to the side this player stands on, but never off the screen
                bool goRight = position.x >= other.x;
                if (right > maxMinigameX) goRight = false;
                if (left < -maxMinigameX) goRight = true;

                if (goRight) position.x = right;
                else position.x = left;
            }
        }

        currentMinigame.transform.position = position;
    }

    void OnMinigameFinished(bool success)
    {
        IsBusy = false;
        currentMinigame = null;

        if (minigameFinished != null)
        {
            minigameFinished(success);
        }
    }

    // Ends the current minigame as a failure, for example when the handyman gets possessed
    public void FailMinigame()
    {
        if (currentMinigame == null) return;

        currentMinigame.Cancel();
        OnMinigameFinished(false);
    }

    // Called by the Possessor ghost. A possessed player can't move or interact.
    public void SetPossessed(bool possessed)
    {
        IsPossessed = possessed;

        if (possessed && possessedSprite != null) spriteRenderer.sprite = possessedSprite;
        else spriteRenderer.sprite = normalSprite;

        // A repair in progress fails
        if (possessed) FailMinigame();
    }

    // Moves the player to this X, with the feet on the current floor
    void SetPosition(float x)
    {
        transform.position = new Vector3(x, CurrentFloor.GetHeight(x), 0f);
    }
}