using UnityEngine;

// Makes an object float slowly up and down (or left and right).
// Put it on the visual child, not on the root, so the object itself stays in place.
public class FloatMotion : MonoBehaviour
{
    // Up = up and down, Right = left and right
    public Vector3 direction = Vector3.up;
    // How far it moves from its start (units)
    public float amount = 0.1f;
    // How fast it moves
    public float speed = 2f;

    Vector3 startPosition;
    float timer;

    void Start()
    {
        startPosition = transform.localPosition;
        // Start at a random point, so not all ghosts float in step
        timer = Random.Range(0f, 10f);
    }

    void Update()
    {
        // Time.deltaTime is 0 while paused, so it stops by itself
        timer += Time.deltaTime;
        float offset = Mathf.Sin(timer * speed) * amount;
        transform.localPosition = startPosition + direction * offset;
    }
}