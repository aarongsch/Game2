using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Minigame: a marker moves back and forth on a bar with red ends
// and a green zone in the middle. Press interact while the marker
// is in the green zone: a hit. Enough hits win. A press outside fails.
// One script, two prefabs: MG_TimingQuick (1 hit) and MG_TimingBar (3 hits).
public class TimingBarMinigame : Minigame
{
    [Header("Timing Bar")]
    public int hitsNeeded = 3;
    // Width of the green zone, as a part of the bar (0.25 = a quarter)
    [Range(0.05f, 0.9f)]
    public float greenZoneSize = 0.25f;
    // How many bar lengths the marker moves per second
    public float markerSpeed = 1.2f;

    [Header("Parts")]
    // The green zone. The script sets its width.
    public Image greenZone;
    // The marker. The script moves it.
    public RectTransform marker;
    // Optional: shows "1 / 3". Hidden when only 1 hit is needed.
    public TextMeshProUGUI hitsText;

    [Header("Colours")]
    public Color zoneColor = new Color(0.2f, 0.8f, 0.2f);
    // The zone's colour after a hit, until the marker has left it
    public Color usedZoneColor = new Color(0.1f, 0.4f, 0.1f);

    int hits;
    // Marker position on the bar: 0 = left end, 1 = right end
    float markerPos;
    // 1 = moving right, -1 = moving left
    float moveDirection;
    // True after a hit until the marker leaves the green zone (stops mashing)
    bool zoneUsed;
    // True in the first frame. The interact key that started this
    // minigame may still count as pressed, so we don't read keys yet.
    bool firstFrame;

    protected override void OnStart()
    {
        hits = 0;
        markerPos = 0f;
        moveDirection = 1f;
        zoneUsed = false;
        firstFrame = true;

        // Make the green zone as wide as greenZoneSize, in the middle of the bar
        float half = greenZoneSize / 2f;
        greenZone.rectTransform.anchorMin = new Vector2(0.5f - half, 0f);
        greenZone.rectTransform.anchorMax = new Vector2(0.5f + half, 1f);
        greenZone.color = zoneColor;

        // With only 1 hit the counter is not needed
        if (hitsText != null)
        {
            hitsText.gameObject.SetActive(hitsNeeded > 1);
        }

        UpdateMarker();
        UpdateHitsText();
    }

    protected override void OnPlay()
    {
        MoveMarker();

        bool inZone = IsInZone();

        // The marker has left the zone: the zone can be hit again
        if (zoneUsed && !inZone)
        {
            zoneUsed = false;
            greenZone.color = zoneColor;
        }

        // Don't read keys in the first frame
        if (firstFrame)
        {
            firstFrame = false;
            return;
        }

        if (!keys.InteractPressed()) return;

        // Pressed outside the green zone
        if (!inZone)
        {
            Fail();
            return;
        }

        // Pressed again in a zone that was just hit: ignore it
        if (zoneUsed) return;

        // A hit
        hits++;
        UpdateHitsText();

        if (hits >= hitsNeeded)
        {
            Succeed();
            return;
        }

        zoneUsed = true;
        greenZone.color = usedZoneColor;
    }

    // Moves the marker and turns it around at the ends
    void MoveMarker()
    {
        markerPos += moveDirection * markerSpeed * Time.deltaTime;

        if (markerPos >= 1f)
        {
            markerPos = 1f;
            moveDirection = -1f;
        }
        else if (markerPos <= 0f)
        {
            markerPos = 0f;
            moveDirection = 1f;
        }

        UpdateMarker();
    }

    bool IsInZone()
    {
        return Mathf.Abs(markerPos - 0.5f) <= greenZoneSize / 2f;
    }

    // Puts the marker at markerPos along the bar (0 = left, 1 = right)
    void UpdateMarker()
    {
        marker.anchorMin = new Vector2(markerPos, 0.5f);
        marker.anchorMax = new Vector2(markerPos, 0.5f);
    }

    void UpdateHitsText()
    {
        if (hitsText != null)
        {
            hitsText.text = hits + " / " + hitsNeeded;
        }
    }
}