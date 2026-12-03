using UnityEngine;

// One floor of the house. The players' feet stand at this object's Y,
// and they can't walk further left or right than the limits.
public class Floor : MonoBehaviour
{
    // 0 = basement, 1 = ground floor, 2 = top floor
    public int floorIndex;

    // Walk limits in world X
    public float leftLimit = -8.5f;
    public float rightLimit = 8.5f;

        // Finds the floor an object at this height belongs to:
    // the highest floor line that is at or below the given Y.
    public static Floor GetFloorAt(float y)
    {
        Floor[] floors = FindObjectsByType<Floor>(FindObjectsSortMode.None);
        Floor best = null;

        foreach (Floor floor in floors)
        {
            float floorY = floor.transform.position.y;

            // Small tolerance, so an object exactly on the line counts too
            if (floorY <= y + 0.01f)
            {
                if (best == null || floorY > best.transform.position.y)
                {
                    best = floor;
                }
            }
        }
        return best;
    }

    // Draws the walk line and the limits in the Scene view
    void OnDrawGizmos()
    {
        float y = transform.position.y;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(leftLimit, y, 0), new Vector3(rightLimit, y, 0));
        Gizmos.DrawLine(new Vector3(leftLimit, y, 0), new Vector3(leftLimit, y + 2f, 0));
        Gizmos.DrawLine(new Vector3(rightLimit, y, 0), new Vector3(rightLimit, y + 2f, 0));
    }
}