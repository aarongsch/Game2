using UnityEngine;

// Shows its pictures one after the other, again and again.
public class FrameAnimation : MonoBehaviour
{
    public GameObject[] frames;
    // Seconds per picture
    public float frameTime = 0.25f;

    int current;
    float timer;

    void OnEnable()
    {
        current = 0;
        timer = 0f;
        ShowFrame();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < frameTime) return;

        timer = 0f;
        current++;
        if (current >= frames.Length) current = 0;
        ShowFrame();
    }

    void ShowFrame()
    {
        for (int i = 0; i < frames.Length; i++)
        {
            frames[i].SetActive(i == current);
        }
    }
}