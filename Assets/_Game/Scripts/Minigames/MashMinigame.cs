using UnityEngine;
using UnityEngine.UI;

// Example minigame: press Left and Right one after the other
// as fast as you can to fill the bar before the time runs out.
public class MashMinigame : Minigame
{
    [Header("Mash")]
    public int pressesNeeded = 12;
    // The bar that fills up (Image Type = Filled)
    public Image progressBar;

    int presses;
    Direction nextDirection;

    protected override void OnStart()
    {
        presses = 0;
        nextDirection = Direction.Left;
        UpdateBar();
    }

    protected override void OnPlay()
    {
        Direction pressed = keys.GetPressedDirection();

        if (pressed == nextDirection)
        {
            presses++;
            UpdateBar();

            // Next time the other direction
            if (nextDirection == Direction.Left)
            {
                nextDirection = Direction.Right;
            }
            else
            {
                nextDirection = Direction.Left;
            }

            if (presses >= pressesNeeded)
            {
                Succeed();
            }
        }
    }

    void UpdateBar()
    {
        progressBar.fillAmount = (float)presses / pressesNeeded;
    }
}