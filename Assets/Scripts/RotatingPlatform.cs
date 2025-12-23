using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{
    public float rotationSpeed = 45f; // Degrees per second
    public bool rotateClockwise = true;

    // Update is called once per frame
    void Update()
    {
        float direction = rotateClockwise ? 1f : -1f;
        transform.Rotate(0, direction * rotationSpeed * Time.deltaTime, 0, Space.Self);
    }
}
