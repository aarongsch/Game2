using UnityEngine;

// Settings for one damage type (wall hole, window ...).
// The electrical box is a damage type too: no material, 0 drain, 0 penalty, weight 0.
[CreateAssetMenu(fileName = "Damage_", menuName = "Phantastic Fixers/Damage")]
public class DamageData : ScriptableObject
{
    public string displayName;
    // Material needed to repair it. Empty = no material needed.
    public ItemData requiredMaterial;
    // The repair minigame
    public Minigame minigamePrefab;

    [Header("Balancing")]
    // Integrity lost per second while broken (in %)
    public float drainPerSecond = 0.2f;
    // Integrity lost when a repair fails (in %)
    public float failPenalty = 5f;
    // How often ghosts pick this type compared to the others. 0 = never.
    public float weight = 1f;

    [Header("Sound")]
    public AudioClip breakSound;
}