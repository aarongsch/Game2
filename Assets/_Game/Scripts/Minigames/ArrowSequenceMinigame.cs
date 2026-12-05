using UnityEngine;
using UnityEngine.UI;

// Minigame: one random arrow at a time. Press it with your own
// direction keys. The arrow disappears, and after a short gap the
// next one appears. After 4 to 6 arrows you win. A wrong key fails.
// The player doesn't know how many arrows are left.
public class ArrowSequenceMinigame : Minigame
{
    [Header("Arrow Sequence")]
    public int minArrows = 4;
    public int maxArrows = 6;
    // Seconds between two arrows (the arrow is hidden meanwhile)
    public float gapTime = 0.15f;
    // The one arrow image. Its sprite points UP; the script turns it.
    public Image arrowImage;

    // How many arrows this time, and how many are done
    int arrowsNeeded;
    int arrowsDone;
    // The arrow the player has to press now
    Direction currentArrow;
    // Counts down while the arrow is hidden. Above 0 = in the gap.
    float gapTimer;

    protected override void OnStart()
    {
        // Random.Range with ints never returns the max, so we add 1
        arrowsNeeded = Random.Range(minArrows, maxArrows + 1);
        arrowsDone = 0;
        gapTimer = 0f;

        ShowNextArrow();
    }

    protected override void OnPlay()
    {
        // In the gap: wait, then show the next arrow. Keys are ignored.
        if (gapTimer > 0f)
        {
            gapTimer -= Time.deltaTime;
            if (gapTimer <= 0f)
            {
                ShowNextArrow();
            }
            return;
        }

        Direction pressed = keys.GetPressedDirection();

        // Nothing pressed this frame
        if (pressed == Direction.None) return;

        // Wrong key
        if (pressed != currentArrow)
        {
            Fail();
            return;
        }

        // Right key
        arrowsDone++;

        if (arrowsDone >= arrowsNeeded)
        {
            Succeed();
            return;
        }

        // Hide the arrow for a moment
        arrowImage.enabled = false;
        gapTimer = gapTime;
    }

    // Picks a random direction (the same one again is allowed),
    // turns the arrow and shows it
    void ShowNextArrow()
    {
        currentArrow = RandomDirection();
        arrowImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, GetAngle(currentArrow));
        arrowImage.enabled = true;
    }

    Direction RandomDirection()
    {
        Direction[] directions = { Direction.Up, Direction.Down, Direction.Left, Direction.Right };
        return directions[Random.Range(0, directions.Length)];
    }

    // How far to turn the up-arrow sprite (degrees, counter-clockwise)
    float GetAngle(Direction direction)
    {
        if (direction == Direction.Left) return 90f;
        if (direction == Direction.Down) return 180f;
        if (direction == Direction.Right) return -90f;
        return 0f;
    }
}