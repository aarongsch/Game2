using System.Collections.Generic;
using UnityEngine;

// Puts a random bonus item on a random free pickup point every few seconds.
public class BonusSpawner : MonoBehaviour
{
    public static BonusSpawner Instance { get; private set; }

    public BonusPickup pickupPrefab;
    // The bonus items that can appear (holy water and cross)
    public ItemData[] bonusItems;
    // Places where they can appear (pivot on the floor line)
    public Transform[] points;

    // The pickup lying at each point, or null if the point is free
    BonusPickup[] lying;
    // Seconds until the next bonus item
    float spawnTimer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        lying = new BonusPickup[points.Length];
        spawnTimer = GameManager.Instance.night.bonusSpawnInterval;
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnBonus();
            spawnTimer = GameManager.Instance.night.bonusSpawnInterval;
        }
    }

    // Puts one bonus item on a random free point. Returns false if all points are taken.
    public bool SpawnBonus()
    {
        // A picked-up pickup is destroyed, and then counts as null
        List<int> free = new List<int>();
        for (int i = 0; i < points.Length; i++)
        {
            if (lying[i] == null) free.Add(i);
        }
        if (free.Count == 0) return false;

        int index = free[Random.Range(0, free.Count)];
        ItemData item = bonusItems[Random.Range(0, bonusItems.Length)];

        BonusPickup pickup = Instantiate(pickupPrefab, points[index].position, Quaternion.identity, transform);
        pickup.Setup(item);
        lying[index] = pickup;
        return true;
    }
}