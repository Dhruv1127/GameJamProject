using UnityEngine;

public class DoorTrigerBox : MonoBehaviour
{
    public LockDoor door;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        
        if (other.TryGetComponent<PlayerKayHolder>(out var keyHolder))
        {
            door.TryOpenDoor(keyHolder);
        }
        else
        {
            Debug.LogWarning("PlayerKeyHolder not found on Player.");
        }
    }
}
