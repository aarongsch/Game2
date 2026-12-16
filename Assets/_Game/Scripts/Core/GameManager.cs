using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Why the night was lost
public enum LoseReason { None, HouseCollapsed, DollEscaped }

// What the game is doing right now
public enum GameState { Playing, Paused, Won, Lost }

// Runs one night: house integrity, clock, pause, win and lose.
// Put it once in the scene. Other scripts use it via GameManager.Instance
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // All nights in order, from easy to hard
    public NightSettings[] nights;
    // Balancing values for this night (set by the script from the list above)
    public NightSettings night;
    // Scene that "Main menu" loads
    public string mainMenuScene = "StartScreen";

    [Header("Panels from Dev 2 (can stay empty for now)")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Sounds")]
    public AudioClip winSound;
    public AudioClip loseSound;

    public GameState State { get; private set; }
    public float HouseHealth { get; private set; }
    public int Stars { get; private set; }
    public LoseReason LoseReason { get; private set; }

    // True while the night is running (not paused, not over)
    public bool IsPlaying
    {
        get { return State == GameState.Playing; }
    }

    // 0 at 00:00, 1 at 06:00
    public float NightProgress
    {
        get { return Mathf.Clamp01(nightTimer / night.nightLength); }
    }

    // The night clock as text, for example "03:20"
    public string ClockText
    {
        get
        {
            int minutes = (int)(NightProgress * 6f * 60f);
            int hours = minutes / 60;
            minutes = minutes % 60;
            return hours.ToString("00") + ":" + minutes.ToString("00");
        }
    }

    // Real seconds since the night started
    float nightTimer;

    // Which night is played: 0 = night 1. Static = it survives loading a scene.
    static int nightIndex;

    // Is there another night after this one?
    public bool HasNextNight
    {
        get { return nightIndex < nights.Length - 1; }
    }

    void Awake()
    {
        Instance = this;
        if (nights.Length > 0) night = nights[nightIndex];
        // In case the last scene ended while paused
        Time.timeScale = 1f;
        State = GameState.Playing;
        HouseHealth = 100f;
        ShowPanel(null);
    }

    void Update()
    {
        // Esc pauses and resumes
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Playing) PauseGame();
            else if (State == GameState.Paused) ResumeGame();
        }

        if (!IsPlaying) return;

        nightTimer += Time.deltaTime;
        if (nightTimer >= night.nightLength) WinGame();
    }

    // Lowers the house integrity. At 0 the night is lost.
    public void DamageHouse(float amount)
    {
        if (!IsPlaying) return;

        HouseHealth = Mathf.Max(HouseHealth - amount, 0f);
        if (HouseHealth <= 0f) LoseGame(LoseReason.HouseCollapsed);
    }

    // Moves the clock forward. Only for testing.
    public void SkipTime(float seconds)
    {
        nightTimer += seconds;
    }

    void WinGame()
    {
        State = GameState.Won;

        if (HouseHealth >= night.threeStarHealth) Stars = 3;
        else if (HouseHealth >= night.twoStarHealth) Stars = 2;
        else if (HouseHealth >= night.oneStarHealth) Stars = 1;
        else Stars = 0;

        // Freeze everything
        Time.timeScale = 0f;
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlaySFX(winSound);
        ShowPanel(winPanel);
        Debug.Log("Night won with " + Stars + " stars");
    }

    public void LoseGame(LoseReason reason)
    {
        // The night can only end once
        if (State == GameState.Won || State == GameState.Lost) return;

        State = GameState.Lost;
        LoseReason = reason;
        Time.timeScale = 0f;
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlaySFX(loseSound);
        ShowPanel(losePanel);
        Debug.Log("Night lost: " + reason);
    }

    public void PauseGame()
    {
        if (State != GameState.Playing) return;

        State = GameState.Paused;
        Time.timeScale = 0f;
        ShowPanel(pausePanel);
    }

    public void ResumeGame()
    {
        if (State != GameState.Paused) return;

        State = GameState.Playing;
        Time.timeScale = 1f;
        ShowPanel(null);
    }

    public void RestartNight()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Loads the scene again with the next night
    public void NextNight()
    {
        if (HasNextNight) nightIndex++;
        RestartNight();
    }

    // Called by the start screen: Play always begins with night 1
    public static void ResetNights()
    {
        nightIndex = 0;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        // The start screen comes from Dev 2 and is not in the build list yet
        if (Application.CanStreamedLevelBeLoaded(mainMenuScene))
            SceneManager.LoadScene(mainMenuScene);
        else
            Debug.LogWarning("Scene " + mainMenuScene + " is not in the Build Settings yet");
    }

    // Shows one panel and hides the others. null hides all.
    void ShowPanel(GameObject panel)
    {
        if (pausePanel != null) pausePanel.SetActive(panel == pausePanel);
        if (winPanel != null) winPanel.SetActive(panel == winPanel);
        if (losePanel != null) losePanel.SetActive(panel == losePanel);
    }
}