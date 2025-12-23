using UnityEngine;

public class PlayerKayHolder : MonoBehaviour
{
    [SerializeField] private int keyCount = 0;

    /// <summary>
    /// Returns true if the player has at least one key.
    /// </summary>
    public bool HasKey()
    {
        return keyCount > 0;
    }

    /// <summary>
    /// Adds a key to the player.
    /// </summary>
    public void AddKey(int amount = 1)
    {
        keyCount += amount;
        Debug.Log("Key added. Total keys: " + keyCount);
    }

    /// <summary>
    /// Uses one key if available.
    /// </summary>
    public bool UseKey()
    {
        if (keyCount <= 0)
            return false;

        keyCount--;
        Debug.Log("Key used. Remaining keys: " + keyCount);
        return true;
    }

    /// <summary>
    /// Optional getter for UI or debugging.
    /// </summary>
    public int GetKeyCount()
    {
        return keyCount;
    }
}
