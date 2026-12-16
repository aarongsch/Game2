using UnityEngine;

// A fixed place where a ghost can appear.
// Put the pivot on the floor line.
public class GhostSpawnPoint : MonoBehaviour
{
    // Only this ghost type can appear here
    public GhostData type;
    // The pictures of this place, for example the ghost girl in the closet.
    // Empty = free place: the ghost floats here with its own sprite.
    public GameObject art;

    // The ghost here right now, or null if the place is free
    public Ghost CurrentGhost { get; set; }

    void Awake()
    {
        ShowArt(false);
    }

    public void ShowArt(bool show)
    {
        if (art != null) art.SetActive(show);
    }

    // Shows the place in the Scene view
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.6f, 0.3f, 1f);
        Gizmos.DrawWireSphere(transform.position + Vector3.up, 0.4f);
    }
}