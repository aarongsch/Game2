using UnityEngine;

// The three ghost types
public enum GhostType { Wrecker, Thief, Possessor }

// Settings for one ghost type
[CreateAssetMenu(fileName = "Ghost_", menuName = "Phantastic Fixers/Ghost")]
public class GhostData : ScriptableObject
{
    public string displayName;
    public GhostType type;
    public Sprite sprite;
    // The exorcism minigame
    public Minigame minigamePrefab;

    [Header("Balancing")]
    // How often this type spawns compared to the others
    public float spawnWeight = 1f;
    // Wrecker: extra damages. Thief: items stolen. Possessor: not used.
    public int effectAmount = 2;
}