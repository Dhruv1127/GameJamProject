using UnityEngine;

public class DoorTriggerSlide : MonoBehaviour
{
    public Transform door;
    public Vector3 openOffset = new(0, 3f, 0);
    public float speed = 3f;

    private bool isPlayerInside = false;
    private Vector3 closedPos;
    private Vector3 openPos;

    void Start()
    {
        closedPos = door.position;
        openPos = door.position + openOffset;
    }

    void Update()
    {
        if (isPlayerInside)
            door.position = Vector3.Lerp(door.position, openPos, Time.deltaTime * speed);
        else
            door.position = Vector3.Lerp(door.position, closedPos, Time.deltaTime * speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerInside = false;
    }
}