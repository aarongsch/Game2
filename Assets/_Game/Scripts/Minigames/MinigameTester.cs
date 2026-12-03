using UnityEngine;
using UnityEngine.InputSystem;

// Test tool for test scenes: T starts the minigame above this object,
// C cancels it. The Console shows the result.
public class MinigameTester : MonoBehaviour
{
    public Minigame minigamePrefab;
    public float extraTime = 0f;

    [Header("Keys to play with")]
    public PlayerKeys wasdKeys;
    public PlayerKeys arrowKeys;
    public bool useArrowKeys = false;

    Minigame current;

    void Update()
    {
        // This test tool may read the keyboard directly, minigames may not
        if (Keyboard.current == null) return;

        if (Keyboard.current.tKey.wasPressedThisFrame && current == null)
        {
            PlayerKeys keys = wasdKeys;
            if (useArrowKeys)
            {
                keys = arrowKeys;
            }

            current = Instantiate(minigamePrefab, transform);
            current.StartMinigame(keys, extraTime, OnFinished);
        }

        if (Keyboard.current.cKey.wasPressedThisFrame && current != null)
        {
            current.Cancel();
            current = null;
            Debug.Log(minigamePrefab.name + ": CANCELLED");
        }
    }

    void OnFinished(bool success)
    {
        current = null;

        if (success)
        {
            Debug.Log(minigamePrefab.name + ": SUCCESS");
        }
        else
        {
            Debug.Log(minigamePrefab.name + ": FAIL");
        }
    }
}