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
    // Two ghosts on the same floor are at least this far apart
    public float minDistance = 1.7f;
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

    // Creates one ghost at a random free place. Returns false if there is no free place.
    public bool SpawnGhost()
    {
        // Only the types that have a free place right now
        List<GhostData> possibleTypes = new List<GhostData>();
        foreach (GhostData type in ghostTypes)
        {
            if (GetFreePoints(type).Count > 0) possibleTypes.Add(type);
        }
        if (possibleTypes.Count == 0) return false;

        GhostData chosenType = PickType(possibleTypes);
        List<GhostSpawnPoint> free = GetFreePoints(chosenType);
        GhostSpawnPoint chosenPoint = free[Random.Range(0, free.Count)];

        Ghost ghost = Instantiate(ghostPrefab, chosenPoint.transform.position, Quaternion.identity, transform);
        ghost.Setup(chosenType, chosenPoint);
        chosenPoint.CurrentGhost = ghost;

        AudioManager.Instance.PlaySFX(spawnSound);
        return true;
    }

    // All places where this type can appear right now
    List<GhostSpawnPoint> GetFreePoints(GhostData type)
    {
        List<GhostSpawnPoint> free = new List<GhostSpawnPoint>();
        foreach (GhostSpawnPoint point in points)
        {
            if (point.type == type && !IsTaken(point)) free.Add(point);
        }
        return free;
    }

    // True if a ghost is at this place or too close to it on the same floor
    bool IsTaken(GhostSpawnPoint point)
    {
        foreach (GhostSpawnPoint other in points)
        {
            if (other.CurrentGhost == null) continue;

            Vector3 difference = other.transform.position - point.transform.position;
            bool sameFloor = Mathf.Abs(difference.y) < 0.5f;
            if (sameFloor && Mathf.Abs(difference.x) < minDistance) return true;
        }
        return false;
    }

    // Picks a ghost type: a type with spawn weight 2 comes twice as often as one with 1
    GhostData PickType(List<GhostData> types)
    {
        float totalWeight = 0f;
        foreach (GhostData type in types) totalWeight += type.spawnWeight;

        float roll = Random.Range(0f, totalWeight);
        foreach (GhostData type in types)
        {
            roll -= type.spawnWeight;
            if (roll <= 0f) return type;
        }
        return types[types.Count - 1];
    }
}