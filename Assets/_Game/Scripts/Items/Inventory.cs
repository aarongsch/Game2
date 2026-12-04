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
}