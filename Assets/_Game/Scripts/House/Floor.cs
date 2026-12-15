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

    // Optional: where the ground goes up or down (world X and Y), from left to right.
    // The ground is a slope between two points. Empty = flat floor.
    public Vector2[] slopePoints;

    // The height of the ground at this X
    public float GetHeight(float x)
    {
        // Flat floor
        if (slopePoints == null || slopePoints.Length == 0) return transform.position.y;

        // Left of the first point
        if (x <= slopePoints[0].x) return slopePoints[0].y;

        // Find the two points we are between
        for (int i = 1; i < slopePoints.Length; i++)
        {
            if (x <= slopePoints[i].x)
            {
                Vector2 left = slopePoints[i - 1];
                Vector2 right = slopePoints[i];

                // 0 = at the left point, 1 = at the right point
                float t = Mathf.InverseLerp(left.x, right.x, x);
                return Mathf.Lerp(left.y, right.y, t);
            }
        }

        // Right of the last point: the normal floor line
        return transform.position.y;
    }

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
        Vector3 start = new Vector3(leftLimit, GetHeight(leftLimit), 0);
        Vector3 end = new Vector3(rightLimit, GetHeight(rightLimit), 0);

        Gizmos.color = Color.green;

        // The walk line, from slope point to slope point
        Vector3 from = start;
        if (slopePoints != null)
        {
            foreach (Vector2 point in slopePoints)
            {
                if (point.x <= leftLimit || point.x >= rightLimit) continue;

                Gizmos.DrawLine(from, point);
                from = point;
            }
        }
        Gizmos.DrawLine(from, end);

        // The limits
        Gizmos.DrawLine(start, start + Vector3.up * 2f);
        Gizmos.DrawLine(end, end + Vector3.up * 2f);
    }
}