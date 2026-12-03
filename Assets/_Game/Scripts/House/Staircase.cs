using UnityEngine;

// Connects two floors. At the bottom end, Up takes a player to the top end.
// At the top end, Down takes a player to the bottom end.
public class Staircase : MonoBehaviour
{
    public Floor lowerFloor;
    public Floor upperFloor;

    // Where the stairs start and end (empty child objects)
    public Transform bottomPoint;
    public Transform topPoint;

    // How close (in X) a player must stand to use the stairs
    public float useDistance = 0.6f;

    // Draws the stairs in the Scene view
    void OnDrawGizmos()
    {
        if (bottomPoint == null || topPoint == null)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(bottomPoint.position, topPoint.position);
        Gizmos.DrawWireSphere(bottomPoint.position, useDistance);
        Gizmos.DrawWireSphere(topPoint.position, useDistance);
    }
}