using UnityEngine;

// All balancing values for one night.
// Nights 2 and 3 would be copies of this file with harder values.
[CreateAssetMenu(fileName = "Night", menuName = "Phantastic Fixers/Night Settings")]
public class NightSettings : ScriptableObject
{
    [Header("Night")]
    public string displayName = "Night 1";
    // Real seconds from 00:00 to 06:00
    public float nightLength = 300f;
    // Integrity (%) needed at 06:00 for 1, 2 and for 3 stars
    public float oneStarHealth = 25f;
    public float twoStarHealth = 50f;
    public float threeStarHealth = 75f;

    [Header("Inventory and backpack")]
    public int maxPerItem = 5;
    public int maxCharge = 10;
    public int startCharge = 4;
    // Charge for a successful exorcism
    public int chargePerExorcism = 3;

    [Header("Ghosts")]
    // Seconds until the first ghost appears
    public float firstGhostDelay = 5f;
    // Seconds between new ghosts at the start and at the end of the night
    public float spawnIntervalStart = 20f;
    public float spawnIntervalEnd = 10f;
    // Seconds between two breaks of one ghost, in the light and in the dark
    public float breakInterval = 12f;
    public float breakIntervalDark = 6f;
    // Seconds before the exorcist can try again after a failed exorcism
    public float retryPause = 2f;

    [Header("Lights out")]
    // Random seconds between two lights outs
    public float lightsOutMinInterval = 60f;
    public float lightsOutMaxInterval = 100f;

    [Header("Bonus items")]
    // Seconds between two bonus item spawns
    public float bonusSpawnInterval = 30f;
    // Extra seconds in the next exorcism with holy water
    public float holyWaterExtraTime = 3f;
}