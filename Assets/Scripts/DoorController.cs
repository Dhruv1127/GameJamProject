using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Vector3 openPosition;
    private Vector3 closedPosition;
    public float speed = 2f;
    public bool isOpen = false;

    void Start()
    {
        closedPosition = transform.position;
    }

    void Update()
    {
        if (isOpen)
            transform.position = Vector3.Lerp(transform.position, openPosition, Time.deltaTime * speed);
        else
            transform.position = Vector3.Lerp(transform.position, closedPosition, Time.deltaTime * speed);
    }

    public void OpenDoor()
    {
        isOpen = true;
    }

    public void CloseDoor()
    {
        isOpen = false;
    }
}
