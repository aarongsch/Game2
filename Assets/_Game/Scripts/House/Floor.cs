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