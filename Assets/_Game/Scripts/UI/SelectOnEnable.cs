using UnityEngine;
using UnityEngine.EventSystems;

// Selects a button when this panel opens, so the menu works with the
// keyboard: arrow keys or WASD to move, Enter to press.
public class SelectOnEnable : MonoBehaviour
{
    // The button that is selected first
    public GameObject firstSelected;

    // The button that was selected last
    GameObject lastSelected;

    void OnEnable()
    {
        if (EventSystem.current == null || firstSelected == null) return;

        lastSelected = firstSelected;
        // Clear first, otherwise the highlight sometimes doesn't show
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    void Update()
    {
        if (EventSystem.current == null) return;

        // A click next to the buttons selects nothing, and then the keys
        // stop working. So select the last button again.
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected != null) lastSelected = selected;
        else EventSystem.current.SetSelectedGameObject(lastSelected);
    }
}