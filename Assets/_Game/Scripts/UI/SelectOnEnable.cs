using UnityEngine;
using UnityEngine.EventSystems;

// Selects a button when this panel opens, so the menu works with the
// keyboard: arrow keys or WASD to move, Enter to press.
public class SelectOnEnable : MonoBehaviour
{
    // The button that is selected first
    public GameObject firstSelected;

    void OnEnable()
    {
        if (EventSystem.current == null || firstSelected == null) return;

        // Clear first, otherwise the highlight sometimes doesn't show
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }
}