using System.Collections.Generic;
using UnityEngine;

public class WorldSwap : MonoBehaviour
{
    public bool redWorldActive = true;

    // Lists populated automatically
    public List<WorldObject> redObjects = new();
    public List<WorldObject> blueObjects = new();

    // Start is called just before any of the Update methods is called the first time
    private void Start()
    {
        foreach (WorldObject obj in blueObjects)
        {
            obj.SetState(!redWorldActive);
        }
    }

    public void ToggleWorld()
    {
        redWorldActive = !redWorldActive;

        foreach (WorldObject obj in redObjects)
        {
            obj.SetState(redWorldActive);
        }

        foreach (WorldObject obj in blueObjects)
        {
            obj.SetState(!redWorldActive);
        }

        // FX feedback (optional)
        Debug.Log("World Switched: " + (redWorldActive ? "RED" : "BLUE"));
    }
}
