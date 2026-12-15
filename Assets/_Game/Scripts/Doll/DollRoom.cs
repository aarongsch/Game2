using UnityEngine;

// The doll room in the attic. If nobody checks the door for too long,
// the doll plays music, then knocks and bends the door more and more,
// then breaks out and the night is lost. Both players can check the door.
public class DollRoom : Interactable
{
    public static DollRoom Instance { get; private set; }

    [Header("Times (seconds since the last check)")]
    public float firstMusicTime = 20f;
    public float secondMusicTime = 40f;
    public float firstKnockTime = 50f;
    // Seconds between two knocks, and between the last knock and the escape
    public float knockPause = 5f;
    // How long the players see the doll before the game is over
    public float showTime = 3f;

    [Header("Pictures")]
    // One picture per knock, the last one is the doll breaking out
    public GameObject[] stages;
    // How far (in units) and how long (in seconds) the door shakes after a knock
    public float shakeAmount = 0.03f;
    public float shakeTime = 1.2f;

    [Header("Sounds")]
    public AudioClip musicSound;
    public AudioClip knockSound;
    public AudioClip escapeSound;
    // Played when a player checks the door
    public AudioClip checkSound;

    // Seconds since the last check
    public float Timer { get; private set; }

    // How often the music has played since the last check
    int musicCount;
    // 0 = normal door, 1 = first picture, 2 = second picture ...
    int stage;
    float shakeTimer;

    // True when the doll has broken out
    bool isOut;
    // Counts down until the game is over
    float outTimer;

    // Where the pictures are when they don't shake
    Vector3 startPosition;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        startPosition = stages[0].transform.localPosition;
        ShowStage(0);
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        // The doll is out: show it for a moment, then the night is lost
        if (isOut)
        {
            outTimer -= Time.deltaTime;
            if (outTimer <= 0f) GameManager.Instance.LoseGame(LoseReason.DollEscaped);
            return;
        }

        Timer += Time.deltaTime;

        // Time for the music?
        int newMusicCount = GetMusicCount();
        if (newMusicCount > musicCount)
        {
            musicCount = newMusicCount;
            AudioManager.Instance.PlaySFX(musicSound);
        }

        // Time for the next knock?
        int newStage = GetStage();
        if (newStage > stage)
        {
            ShowStage(newStage);

            // The last picture: the doll breaks out
            if (stage == stages.Length)
            {
                BreakOut();
                return;
            }

            AudioManager.Instance.PlaySFX(knockSound);
            shakeTimer = shakeTime;
        }

        if (shakeTimer > 0f) Shake();
    }

    // Both players can check the door, but not when it is too late
    public override bool CanInteract(PlayerController player)
    {
        return !isOut;
    }

    // Everything starts again from 0
    public override void Interact(PlayerController player)
    {
        Timer = 0f;
        musicCount = 0;
        shakeTimer = 0f;
        ShowStage(0);
        AudioManager.Instance.PlaySFX(checkSound);
    }

    // Test only (DebugInfo key U): pretend more time has passed
    public void AddTime(float seconds)
    {
        if (!isOut) Timer += seconds;
    }

    void BreakOut()
    {
        isOut = true;
        outTimer = showTime;
        AudioManager.Instance.PlaySFX(escapeSound);
    }

    // Moves the current picture a little left and right
    void Shake()
    {
        shakeTimer -= Time.deltaTime;

        float offset = Random.Range(-shakeAmount, shakeAmount);
        // Done: back to the exact position
        if (shakeTimer <= 0f) offset = 0f;

        stages[stage - 1].transform.localPosition = startPosition + new Vector3(offset, 0f, 0f);
    }

    // How often the music should have played by now
    int GetMusicCount()
    {
        if (Timer >= secondMusicTime) return 2;
        if (Timer >= firstMusicTime) return 1;
        return 0;
    }

    // Which picture belongs to this time. 0 = none.
    int GetStage()
    {
        if (Timer < firstKnockTime) return 0;

        int number = 1 + (int)((Timer - firstKnockTime) / knockPause);
        return Mathf.Min(number, stages.Length);
    }

    // Shows one picture and hides the others. 0 hides all.
    void ShowStage(int newStage)
    {
        stage = newStage;

        for (int i = 0; i < stages.Length; i++)
        {
            stages[i].SetActive(i == stage - 1);
            stages[i].transform.localPosition = startPosition;
        }
    }
}