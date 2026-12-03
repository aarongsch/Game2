using UnityEngine;

// Keeps the whole 1920x1080 house visible on any screen shape.
// On 16:10 screens the camera shows a bit more above and below.
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    // Size of the house in world units (1920 x 1080 pixels at 100 pixels per unit)
    public float targetWidth = 19.2f;
    public float targetHeight = 10.8f;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        Fit();
    }

    void Update()
    {
        // The window can change size (Game view, windowed mode), so check every frame
        Fit();
    }

    void Fit()
    {
        float screenAspect = (float)Screen.width / Screen.height;

        // Camera size needed so the full height fits
        float sizeForHeight = targetHeight / 2f;

        // Camera size needed so the full width fits
        float sizeForWidth = targetWidth / screenAspect / 2f;

        // Take the bigger one, so both width and height fit
        cam.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
    }
}