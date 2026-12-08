using UnityEngine;

// The doll room on the top floor. The longer nobody checks on the doll,
// the louder it gets. If nobody opens the door in time, the doll gets out
// and the night is lost. Both players can open the door.
public class DollRoom : Interactable
{
    public static DollRoom Instance { get; private set; }

    [Header("Times (seconds since the last check)")]
    public float rumbleTime = 20f;
    public float footstepsTime = 40f;
    public float scratchTime = 60f;
    public float escapeTime = 65f;

    [Header("Opening the door")]
    // How long the players see the doll
    public float showTime = 1.5f;
    // How long the room flickers before the door closes
    public float flickerTime = 0.3f;

    [Header("Parts")]
    // The closed door. Hidden while the door is open.
    public GameObject door;
    // The room behind the door. Only shown while the door is open.
    public GameObject roomInside;
    // The doll in its 4 positions: 0 sitting, 1 moving, 2 at the door, 3 outside
    public GameObject[] dollStages;
    // How far (in units) the door shakes when the doll scratches
    public float shakeAmount = 0.05f;

    [Header("Sounds")]
    public AudioClip rumbleSound;
    public AudioClip footstepsSound;
    public AudioClip scratchSound;
    public AudioClip openSound;
    public AudioClip escapeSound;
    // The sound of the current level is played again every few seconds
    public float soundRepeat = 3f;

    // Seconds since the last check
    public float Timer { get; private set; }

    // 0 = quiet, 1 = rumbling, 2 = footsteps, 3 = scratching, 4 = out
    int lastLevel;
    float soundTimer;

    bool isOpen;
    // Counts down while the door is open
    float openTimer;
    Vector3 doorStartPosition;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        doorStartPosition = door.transform.localPosition;
        CloseDoor();
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        // While the door is open the timer doesn't run
        if (isOpen)
        {
            UpdateOpenDoor();
            return;
        }

        Timer += Time.deltaTime;
        int level = GetLevel();

        if (level >= 4)
        {
            Escape();
            return;
        }

        // A new level: play its sound right away
        if (level != lastLevel)
        {
            lastLevel = level;
            soundTimer = 0f;
        }

        // Then play it again every few seconds
        soundTimer -= Time.deltaTime;
        if (soundTimer <= 0f)
        {
            PlayLevelSound(level);
            soundTimer = soundRepeat;
        }

        // Scratching: the door shakes left and right
        if (level == 3)
        {
            float offset = Random.Range(-shakeAmount, shakeAmount);
            door.transform.localPosition = doorStartPosition + new Vector3(offset, 0f, 0f);
        }
    }

    // Both players can open the door, but not while it is already open
    public override bool CanInteract(PlayerController player)
    {
        return !isOpen;
    }

    public override void Interact(PlayerController player)
    {
        isOpen = true;
        openTimer = showTime + flickerTime;

        door.transform.localPosition = doorStartPosition;
        door.SetActive(false);
        roomInside.SetActive(true);

        // Show where the doll is right now
        ShowDoll(GetDollStage(GetLevel()));
        AudioManager.Instance.PlaySFX(openSound);
    }

    // Test only (DebugInfo key U): pretend more time has passed
    public void AddTime(float seconds)
    {
        if (!isOpen) Timer += seconds;
    }

    void UpdateOpenDoor()
    {
        openTimer -= Time.deltaTime;

        if (openTimer <= 0f)
        {
            CloseDoor();
            return;
        }

        // The last part: the room flickers, and the doll sits again
        if (openTimer <= flickerTime)
        {
            // On and off every 0.05 seconds
            bool visible = (int)(openTimer / 0.05f) % 2 == 0;
            roomInside.SetActive(visible);

            if (visible) ShowDoll(0);
            else ShowDoll(-1);
        }
    }

    void CloseDoor()
    {
        isOpen = false;
        Timer = 0f;
        lastLevel = 0;

        door.SetActive(true);
        roomInside.SetActive(false);
        ShowDoll(-1);
    }

    void Escape()
    {
        door.transform.localPosition = doorStartPosition;
        ShowDoll(3);
        AudioManager.Instance.PlaySFX(escapeSound);
        GameManager.Instance.LoseGame(LoseReason.DollEscaped);
    }

    // 0 = quiet, 1 = rumbling, 2 = footsteps, 3 = scratching, 4 = out
    int GetLevel()
    {
        if (Timer >= escapeTime) return 4;
        if (Timer >= scratchTime) return 3;
        if (Timer >= footstepsTime) return 2;
        if (Timer >= rumbleTime) return 1;
        return 0;
    }

    // Which doll picture fits a level: 0 sitting, 1 moving, 2 at the door, 3 outside
    int GetDollStage(int level)
    {
        if (level >= 4) return 3;
        if (level == 3) return 2;
        if (level == 2) return 1;
        return 0;
    }

    void PlayLevelSound(int level)
    {
        if (level == 1) AudioManager.Instance.PlaySFX(rumbleSound);
        if (level == 2) AudioManager.Instance.PlaySFX(footstepsSound);
        if (level == 3) AudioManager.Instance.PlaySFX(scratchSound);
    }

    // Shows one doll picture and hides the others. -1 = hide all.
    void ShowDoll(int stage)
    {
        for (int i = 0; i < dollStages.Length; i++)
        {
            dollStages[i].SetActive(i == stage);
        }
    }
}