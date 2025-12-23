using System.Collections.Generic;
using UnityEngine;

public class ButtonTrigger : MonoBehaviour
{
    public DoorController door;

    private HashSet<Collider> insideObjects = new();
    public int requiredCount = 2;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Box"))
        {
            insideObjects.Add(other);
            CheckCount();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (insideObjects.Contains(other))
        {
            insideObjects.Remove(other);
            CheckCount();
        }
    }

    void CheckCount()
    {
        if (insideObjects.Count >= requiredCount)
            door.OpenDoor();
        else
            door.CloseDoor();
    }
}
