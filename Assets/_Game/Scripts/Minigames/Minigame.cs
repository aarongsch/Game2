using UnityEngine;
using UnityEngine.UI;

// Base class for every minigame. A minigame is a prefab that floats above
// the player's head. Inherit from this class, fill in OnStart() and OnPlay(),
// and call Succeed() or Fail() when the player wins or loses.
// Don't write your own Update() in a minigame: put your logic in OnPlay().
public abstract class Minigame : MonoBehaviour
{
    [Header("Minigame")]
    // Seconds the player has. At 0 the base calls Fail() for you.
    public float timeLimit = 5f;
    // Optional: the bar that shows the time left (Image Type = Filled)
    public Image timeBar;

    // The keys of the player who plays. Read keys ONLY through this.
    protected PlayerKeys keys;
    // Seconds left. Counts down by itself.
    protected float timeLeft;

    float totalTime;
    bool running;
    System.Action<bool> onFinished;

    // ---- Override these in your minigame ----

    // Set up your minigame here (for example pick random arrows)
    protected virtual void OnStart()
    {
    }

    // Your logic. Runs every frame while the minigame is running.
    protected abstract void OnPlay();

    // ---- Call these from your minigame ----

    protected void Succeed()
    {
        Finish(true);
    }

    protected void Fail()
    {
        Finish(false);
    }

    // ---- Used by the game (PlayerController, MinigameTester), not by minigames ----

    // Starts the minigame. "finished" is called with true (won) or false (lost).
    public void StartMinigame(PlayerKeys playerKeys, float extraTime, System.Action<bool> finished)
    {
        keys = playerKeys;
        totalTime = timeLimit + extraTime;
        timeLeft = totalTime;
        onFinished = finished;
        running = true;

        UpdateTimeBar();
        OnStart();
    }

    // Stops the minigame without a result, for example when the player gets possessed
    public void Cancel()
    {
        running = false;
        Destroy(gameObject);
    }

    protected void Update()
    {
        if (!running) return;

        // The game is paused: don't read keys and don't count down
        if (Time.timeScale == 0f) return;

        OnPlay();

        // OnPlay may have called Succeed() or Fail()
        if (!running) return;

        timeLeft -= Time.deltaTime;
        UpdateTimeBar();

        if (timeLeft <= 0f)
        {
            Fail();
        }
    }

    void UpdateTimeBar()
    {
        if (timeBar != null)
        {
            timeBar.fillAmount = timeLeft / totalTime;
        }
    }

    void Finish(bool success)
    {
        // Only finish once
        if (!running) return;

        running = false;
        Destroy(gameObject);

        if (onFinished != null)
        {
            onFinished(success);
        }
    }
}