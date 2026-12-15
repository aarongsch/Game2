using UnityEngine;
using UnityEngine.EventSystems;

// Makes a button a bit bigger while it is selected with the keyboard
// or the mouse is over it. Uses unscaled time, so it also works on the
// pause, win and lose panels, where the game is frozen.
public class ButtonHoverScale : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler, IPointerClickHandler
{
    // Size while selected (1 = normal)
    public float hoverScale = 1.1f;
    // How fast it grows and shrinks
    public float speed = 12f;

    Vector3 normalScale;
    bool selected;
    bool hovered;

    void Awake()
    {
        normalScale = transform.localScale;
    }

    void OnDisable()
    {
        // The panel was hidden: start small next time
        selected = false;
        hovered = false;
        transform.localScale = normalScale;
    }

    void Update()
    {
        float target = 1f;
        if (selected || hovered) target = hoverScale;

        transform.localScale = Vector3.Lerp(transform.localScale, normalScale * target, speed * Time.unscaledDeltaTime);
    }

    // Unity calls these by itself (keyboard selection and mouse)
    public void OnSelect(BaseEventData eventData) { selected = true; }
    public void OnDeselect(BaseEventData eventData) { selected = false; }
    public void OnPointerEnter(PointerEventData eventData) { hovered = true; }
    public void OnPointerExit(PointerEventData eventData) { hovered = false; }
    // Pressed with Enter or clicked with the mouse
    public void OnSubmit(BaseEventData eventData) { PlayClick(); }
    public void OnPointerClick(PointerEventData eventData) { PlayClick(); }

    void PlayClick()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonSound();
    }
}