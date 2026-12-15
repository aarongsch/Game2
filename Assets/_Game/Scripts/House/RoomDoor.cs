using UnityEngine;

// A door inside the house. It opens by itself while a player is near
// and closes again a moment after everybody has left.
public class RoomDoor : MonoBehaviour
{
    // The two pictures of the door, only one is visible at a time
    public GameObject closedVisual;
    public GameObject openVisual;

    // Where the door stands: on the floor line, in the doorway (empty child object)
    public Transform doorPoint;

    // How close (in X) a player must be to open it
    public float openRange = 0.8f;
    // Seconds the door stays open after the last player has left
    public float closeDelay = 0.4f;

    [Header("Sounds (optional)")]
    public AudioClip openSound;
    public AudioClip closeSound;

    PlayerController[] players;
    Floor floor;
    bool isOpen;
    float closeTimer;

    void Start()
    {
        players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        floor = Floor.GetFloorAt(doorPoint.position.y);

        // The night starts with closed doors
        ShowDoor(false);
    }

    void Update()
    {
        if (IsPlayerNear())
        {
            closeTimer = closeDelay;

            if (!isOpen)
            {
                ShowDoor(true);
                PlaySound(openSound);
            }
        }
        else if (isOpen)
        {
            closeTimer -= Time.deltaTime;

            if (closeTimer <= 0f)
            {
                ShowDoor(false);
                PlaySound(closeSound);
            }
        }
    }

    // Is at least one player on this floor and close to the door?
    bool IsPlayerNear()
    {
        foreach (PlayerController player in players)
        {
            if (player.CurrentFloor != floor) continue;

            float distance = Mathf.Abs(player.transform.position.x - doorPoint.position.x);
            if (distance <= openRange) return true;
        }
        return false;
    }

    void ShowDoor(bool open)
    {
        isOpen = open;
        openVisual.SetActive(open);
        closedVisual.SetActive(!open);
    }

    void PlaySound(AudioClip clip)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clip);
    }

    // Shows the range in the Scene view
    void OnDrawGizmos()
    {
        if (doorPoint == null) return;

        Vector3 center = doorPoint.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(center + Vector3.left * openRange, center + Vector3.right * openRange);
    }
}
