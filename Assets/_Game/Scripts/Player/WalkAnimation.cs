using UnityEngine;

// Changes the player's picture while walking.
// Put it on the player (next to PlayerController).
public class WalkAnimation : MonoBehaviour
{
    // The walking pictures, in order. Empty = the player keeps standing.
    public Sprite[] frames;
    // Seconds per picture
    public float frameTime = 0.15f;

    PlayerController player;
    Sprite standSprite;
    Vector3 lastPosition;
    float timer;

    void Start()
    {
        player = GetComponent<PlayerController>();
        standSprite = player.spriteRenderer.sprite;
        lastPosition = transform.position;
    }

    // After all Update calls, so the player has already moved
    void LateUpdate()
    {
        // Paused: keep the picture
        if (Time.timeScale == 0f) return;

        // Walking = the player has moved since the last frame
        bool isWalking = transform.position != lastPosition;
        lastPosition = transform.position;

        // No pictures yet, or possessed: PlayerController shows the right picture
        if (frames.Length == 0 || player.IsPossessed) return;

        if (!isWalking)
        {
            timer = 0f;
            player.spriteRenderer.sprite = standSprite;
            return;
        }

        // Which picture is next? % starts again after the last one.
        int index = (int)(timer / frameTime) % frames.Length;
        player.spriteRenderer.sprite = frames[index];
        timer += Time.deltaTime;
    }
}