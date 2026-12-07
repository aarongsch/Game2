using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Minigame: press Up, Right, Down, Left in a circle (clockwise),
// like turning a crank. Enough full turns win. A wrong key doesn't
// count, so the time is the only pressure.
public class CrankMinigame : Minigame
{
    [Header("Crank")]
    public int turnsNeeded = 3;
    // How fast the handle turns to its new position (degrees per second)
    public float handleSpeed = 900f;

    [Header("Parts")]
    // The crank's handle. Its pivot is at the bottom, in the crank's middle.
    public RectTransform handle;
    // Shows the next key to press. The sprite points UP; the script turns it.
    public Image nextArrow;
    // Optional: shows the full turns, for example "1 / 3"
    public TextMeshProUGUI turnsText;

    // One turn, clockwise
    Direction[] order = { Direction.Up, Direction.Right, Direction.Down, Direction.Left };

    // Right keys pressed so far (4 = one full turn)
    int presses;
    // The handle's angle now, and the angle it turns to
    float handleAngle;
    float targetAngle;

    protected override void OnStart()
    {
        presses = 0;

        // The handle starts pointing left (90 degrees), because Up comes next
        handleAngle = 90f;
        targetAngle = 90f;
        handle.localEulerAngles = new Vector3(0f, 0f, handleAngle);

        UpdateNextArrow();
        UpdateTurnsText();
    }

    protected override void OnPlay()
    {
        // Turn the handle smoothly to its new position
        handleAngle = Mathf.MoveTowards(handleAngle, targetAngle, handleSpeed * Time.deltaTime);
        handle.localEulerAngles = new Vector3(0f, 0f, handleAngle);

        Direction pressed = keys.GetPressedDirection();

        // Nothing pressed this frame
        if (pressed == Direction.None) return;

        // A wrong key doesn't count
        if (pressed != NextDirection()) return;

        // Right key: a quarter turn clockwise (clockwise = minus degrees)
        presses++;
        targetAngle -= 90f;
        UpdateTurnsText();

        if (presses >= turnsNeeded * 4)
        {
            Succeed();
            return;
        }

        UpdateNextArrow();
    }

    // The key the player has to press next
    Direction NextDirection()
    {
        // % 4 = the rest after dividing by 4, so it goes 0, 1, 2, 3, 0, 1 ...
        return order[presses % 4];
    }

    void UpdateNextArrow()
    {
        nextArrow.rectTransform.localEulerAngles = new Vector3(0f, 0f, GetAngle(NextDirection()));
    }

    void UpdateTurnsText()
    {
        if (turnsText != null)
        {
            // Full turns only: 7 presses = 1 full turn
            turnsText.text = (presses / 4) + " / " + turnsNeeded;
        }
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