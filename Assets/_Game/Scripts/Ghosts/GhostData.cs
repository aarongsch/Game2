using UnityEngine;

// The three ghost types
public enum GhostType { Wrecker, Thief, Possessor }

// Settings for one ghost type
[CreateAssetMenu(fileName = "Ghost_", menuName = "Phantastic Fixers/Ghost")]
public class GhostData : ScriptableObject
{
    public string displayName;
    public GhostType type;
    // Floating sprite for the free places. Only the Wrecker has one.
    public Sprite sprite;
    // Shown for a moment when it breaks something (Wrecker)
    public Sprite angrySprite;
    // Shown while it flies into the handyman (Possessor)
    public Sprite flySprite;
    // The exorcism minigame
    public Minigame minigamePrefab;

    [Header("Balancing")]
    // How often this type spawns compared to the others
    public float spawnWeight = 1f;
    // Wrecker: extra damages. Thief: items stolen. Possessor: not used.
    public int effectAmount = 2;
}