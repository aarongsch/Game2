using UnityEngine;
using UnityEngine.InputSystem;

// The four directions a player can press. None = nothing pressed.
public enum Direction { None, Up, Down, Left, Right }

// Reads the keys of ONE player. Other scripts ask this component
// instead of reading the keyboard, so the same code works for both players.
public class PlayerKeys : MonoBehaviour
{
    [Header("Directions")]
    public Key up = Key.W;
    public Key down = Key.S;
    public Key left = Key.A;
    public Key right = Key.D;

    [Header("Interact (the second key is optional)")]
    public Key interact = Key.E;
    public Key interactAlt = Key.None;

    // Returns the direction pressed THIS frame, or None
    public Direction GetPressedDirection()
    {
        if (WasPressed(up)) return Direction.Up;
        if (WasPressed(down)) return Direction.Down;
        if (WasPressed(left)) return Direction.Left;
        if (WasPressed(right)) return Direction.Right;
        return Direction.None;
    }

    // True while the key for this direction is held down
    public bool IsHeld(Direction direction)
    {
        if (direction == Direction.Up) return IsDown(up);
        if (direction == Direction.Down) return IsDown(down);
        if (direction == Direction.Left) return IsDown(left);
        if (direction == Direction.Right) return IsDown(right);
        return false;
    }

    // True in the frame an interact key is pressed
    public bool InteractPressed()
    {
        return WasPressed(interact) || WasPressed(interactAlt);
    }

    // True in the frame the key goes down
    bool WasPressed(Key key)
    {
        if (key == Key.None || Keyboard.current == null) return false;
        return Keyboard.current[key].wasPressedThisFrame;
    }

    // True while the key is down
    bool IsDown(Key key)
    {
        if (key == Key.None || Keyboard.current == null) return false;
        return Keyboard.current[key].isPressed;
    }
}