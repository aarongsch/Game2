using UnityEngine;
using UnityEngine.Rendering.Universal;

// Put this on a 2D light that should only shine during lights out
// (the players' lanterns, the ghosts' glow).
[RequireComponent(typeof(Light2D))]
public class DarkOnlyLight : MonoBehaviour
{
    Light2D light2D;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
    }

    void Update()
    {
        light2D.enabled = LightsOutManager.Instance != null && LightsOutManager.Instance.IsDark;
    }
}