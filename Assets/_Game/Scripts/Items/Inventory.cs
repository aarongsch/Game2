using System.Collections.Generic;
using UnityEngine;

// The shared inventory of both players: materials and bonus items.
public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    // How many of each item the team has. Items not in here have 0.
    Dictionary<ItemData, int> counts = new Dictionary<ItemData, int>();

    void Awake()
    {
        Instance = this;
    }

    public int GetCount(ItemData item)
    {
        if (item == null) return 0;
        if (counts.ContainsKey(item)) return counts[item];
        return 0;
    }

    // True if the team already has the max of this item
    public bool IsFull(ItemData item)
    {
        return GetCount(item) >= GameManager.Instance.night.maxPerItem;
    }

    // Adds one item. Returns false if it is full.
    public bool Add(ItemData item)
    {
        if (item == null || IsFull(item)) return false;

        counts[item] = GetCount(item) + 1;
        return true;
    }

    // Uses up one item. Returns false if the team has none.
    public bool Remove(ItemData item)
    {
        if (GetCount(item) <= 0) return false;

        counts[item] = GetCount(item) - 1;
        return true;
    }

    // Takes up to "amount" random items (the thief). Returns how many were taken.
    public int RemoveRandom(int amount)
    {
        int taken = 0;

        for (int i = 0; i < amount; i++)
        {
            // All items the team has at least one of
            List<ItemData> owned = new List<ItemData>();
            foreach (ItemData item in counts.Keys)
            {
                if (counts[item] > 0) owned.Add(item);
            }

            // Nothing left to steal
            if (owned.Count == 0) break;

            Remove(owned[Random.Range(0, owned.Count)]);
            taken++;
        }

        return taken;
    }

    // Uses up one bonus item of this kind (holy water or cross).
    // Returns false if the team has none.
    public bool UseBonus(ItemKind kind)
    {
        // First find one, then remove it (a dictionary can't change while we loop over it)
        ItemData found = null;
        foreach (ItemData item in counts.Keys)
        {
            if (item.kind == kind && counts[item] > 0) found = item;
        }

        if (found == null) return false;

        Remove(found);
        return true;
    }
}