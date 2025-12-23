using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public Vector3 offset = new(0f, 3f, -7f);   // Offset between the camera and the player

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    // This function is called every fixed framerate frame, if the MonoBehaviour is enabled
    private void FixedUpdate()
    {
        if (player != null)
        {
            // Update the camera's position to follow the player with the specified offset
            transform.position = player.position + offset;
        }
    }
}