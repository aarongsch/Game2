using UnityEngine;
using UnityEngine.Rendering.Universal;

// Lights out: at random times the whole house goes dark and the electrical box breaks.
// When the handyman repairs the box, the lights come back on.
public class LightsOutManager : MonoBehaviour
{
    public static LightsOutManager Instance { get; private set; }

    // The Global Light 2D of the scene
    public Light2D globalLight;
    // The electrical box in the basement (a DamageSpot with no material)
    public DamageSpot electricalBox;
    // Light intensity in the dark (the normal value is read at the start)
    public float darkIntensity = 0.15f;
    // How fast the light fades (intensity per second)
    public float fadeSpeed = 2f;

    [Header("Sounds")]
    public AudioClip lightsOutSound;
    public AudioClip lightsOnSound;

    public bool IsDark { get; private set; }

    float normalIntensity;
    // Seconds until the next lights out
    float timer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        normalIntensity = globalLight.intensity;
        timer = RandomInterval();
    }

    void Update()
    {
        // Fade the light a little towards dark or bright every frame
        float target = normalIntensity;
        if (IsDark) target = darkIntensity;
        globalLight.intensity = Mathf.MoveTowards(globalLight.intensity, target, fadeSpeed * Time.deltaTime);

        if (!GameManager.Instance.IsPlaying) return;

        if (IsDark)
        {
            // The handyman repaired the box: lights on
            if (!electricalBox.IsBroken) EndLightsOut();
        }
        else
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) StartLightsOut();
        }
    }

    public void StartLightsOut()
    {
        if (IsDark) return;

        IsDark = true;
        electricalBox.Break();
        AudioManager.Instance.PlaySFX(lightsOutSound);
    }

    void EndLightsOut()
    {
        IsDark = false;
        timer = RandomInterval();
        AudioManager.Instance.PlaySFX(lightsOnSound);
    }

    float RandomInterval()
    {
        NightSettings night = GameManager.Instance.night;
        return Random.Range(night.lightsOutMinInterval, night.lightsOutMaxInterval);
    }
}