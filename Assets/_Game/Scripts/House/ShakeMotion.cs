using UnityEngine;

// Makes an object tremble around its start position.
public class ShakeMotion : MonoBehaviour
{
    // How far it moves (units)
    public float amount = 0.02f;

    Vector3 startPosition;

    void Awake()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Paused: don't shake
        if (Time.timeScale == 0f) return;

        float x = Random.Range(-amount, amount);
        float y = Random.Range(-amount, amount);
        transform.localPosition = startPosition + new Vector3(x, y, 0f);
    }
}