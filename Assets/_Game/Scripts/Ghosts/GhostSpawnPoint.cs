using UnityEngine;

// A fixed place where a ghost can appear. Use one per room,
// so there is never more than one ghost in a room.
// Put the pivot on the floor line.
public class GhostSpawnPoint : MonoBehaviour
{
    // The ghost here right now, or null if the place is free
    public Ghost CurrentGhost { get; set; }

    // Shows the place in the Scene view
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.6f, 0.3f, 1f);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.3f, 0.4f);
    }
}