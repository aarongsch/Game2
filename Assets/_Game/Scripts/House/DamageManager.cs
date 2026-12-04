using System.Collections.Generic;
using UnityEngine;

// Breaks random spots in the house. Ghosts call it (B2).
// Spots with weight 0 (the electrical box) are never picked.
public class DamageManager : MonoBehaviour
{
    public static DamageManager Instance { get; private set; }

    // All damage spots in the scene
    DamageSpot[] spots;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        spots = FindObjectsByType<DamageSpot>(FindObjectsSortMode.None);
    }

    // Breaks a random free spot on this floor (null = any floor).
    // Returns false if there is no free spot.
    public bool BreakRandom(Floor floor)
    {
        // Collect the free spots and add up their weights
        List<DamageSpot> free = new List<DamageSpot>();
        float totalWeight = 0f;

        foreach (DamageSpot spot in spots)
        {
            if (spot.IsBroken) continue;
            if (spot.data.weight <= 0f) continue;
            if (floor != null && spot.GetFloor() != floor) continue;

            free.Add(spot);
            totalWeight += spot.data.weight;
        }

        if (free.Count == 0) return false;

        // Pick one: a spot with weight 2 is picked twice as often as one with weight 1
        float roll = Random.Range(0f, totalWeight);
        foreach (DamageSpot spot in free)
        {
            roll -= spot.data.weight;
            if (roll <= 0f)
            {
                spot.Break();
                return true;
            }
        }

        // Only reached because of rounding: take the last one
        free[free.Count - 1].Break();
        return true;
    }

    // Tries this floor first. If it is full, any other floor.
    public bool BreakSomething(Floor floor)
    {
        if (BreakRandom(floor)) return true;
        return BreakRandom(null);
    }
}