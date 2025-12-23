using UnityEngine;

public class LockDoor : MonoBehaviour
{
    public Transform Pos;
    public Vector3 openPosition;
    private Vector3 closedPosition;
    public float speed = 2f;

    private bool isOpen = false;


    void Start()
    {
        closedPosition = transform.position;
        openPosition = Pos.position;
    }

    void Update()
    {
        if (isOpen)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                openPosition,
                Time.deltaTime * speed
            );
        }
    }

    public void TryOpenDoor(PlayerKayHolder keyHolder)
    {
        if (keyHolder == null)
            return;

        if (keyHolder.UseKey())
        {
            OpenDoor();
        }
        else
        {
            Debug.Log("Door is locked. No key.");
        }
    }

    private void OpenDoor()
    {
        isOpen = true;
        Debug.Log("Door opening...");
    }
}
