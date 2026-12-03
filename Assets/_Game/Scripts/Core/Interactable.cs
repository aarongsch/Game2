using UnityEngine;

// Base class for everything a player can use with the interact key:
// damage spots, ghosts, the electrical box, the doll room door ...
// A new kind of object inherits from it and fills in Interact().
public abstract class Interactable : MonoBehaviour
{
    // How close (in X) a player must stand to use it
    public float interactRange = 1f;

    // The floor this object is on, found from its height the first time
    Floor floor;

    // Which floor this object is on.
    // Something that moves between floors can override this (comes in B3).
    public virtual Floor GetFloor()
    {
        if (floor == null)
        {
            floor = Floor.GetFloorAt(transform.position.y);
        }
        return floor;
    }

    // May this player use it right now? Override it to add rules,
    // for example "only the handyman" or "only while broken".
    public virtual bool CanInteract(PlayerController player)
    {
        return true;
    }

    // What happens when a player presses the interact key here
    public abstract void Interact(PlayerController player);

    // Shows the range in the Scene view when the object is selected
    void OnDrawGizmosSelected()
    {
        Vector3 center = transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(center + Vector3.left * interactRange, center + Vector3.right * interactRange);
    }
}