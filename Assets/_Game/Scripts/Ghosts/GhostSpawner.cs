using System.Collections.Generic;
using UnityEngine;

// Creates ghosts at free spawn points.
// At the start of the night slowly, at the end quickly.
public class GhostSpawner : MonoBehaviour
{
    public static GhostSpawner Instance { get; private set; }

    public Ghost ghostPrefab;
    // The ghost types that can appear (drag in all 3)
    public GhostData[] ghostTypes;
    public AudioClip spawnSound;

    GhostSpawnPoint[] points;
    // Seconds until the next ghost
    float spawnTimer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        points = FindObjectsByType<GhostSpawnPoint>(FindObjectsSortMode.None);
        // The first ghost comes earlier, so the night starts quickly
        spawnTimer = GameManager.Instance.night.firstGhostDelay;
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnGhost();
            spawnTimer = CurrentInterval();
        }
    }

    // Seconds between two ghosts right now: goes from start to end over the night
    float CurrentInterval()
    {
        NightSettings night = GameManager.Instance.night;
        return Mathf.Lerp(night.spawnIntervalStart, night.spawnIntervalEnd, GameManager.Instance.NightProgress);
    }

    // Creates one ghost at a random free point. Returns false if all rooms have a ghost.
    public bool SpawnGhost()
    {
        List<GhostSpawnPoint> free = new List<GhostSpawnPoint>();
        foreach (GhostSpawnPoint point in points)
        {
            if (point.CurrentGhost == null) free.Add(point);
        }
        if (free.Count == 0) return false;

        GhostSpawnPoint chosen = free[Random.Range(0, free.Count)];
        Ghost ghost = Instantiate(ghostPrefab, chosen.transform.position, Quaternion.identity, transform);
        ghost.Setup(PickType(), chosen);
        chosen.CurrentGhost = ghost;

        AudioManager.Instance.PlaySFX(spawnSound);
        return true;
    }

    // Picks a ghost type: a type with spawn weight 2 comes twice as often as one with 1
    GhostData PickType()
    {
        float totalWeight = 0f;
        foreach (GhostData type in ghostTypes) totalWeight += type.spawnWeight;

        float roll = Random.Range(0f, totalWeight);
        foreach (GhostData type in ghostTypes)
        {
            roll -= type.spawnWeight;
            if (roll <= 0f) return type;
        }
        return ghostTypes[ghostTypes.Length - 1];
    }
}