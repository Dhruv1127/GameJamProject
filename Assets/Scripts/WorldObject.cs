using UnityEngine;

public class WorldObject : MonoBehaviour
{
    public enum WorldType { Red, Blue }
    public WorldType worldType;

    public Rigidbody rb;
    private MeshRenderer meshRenderer;
    private Collider col;
    private WorldSwap manager;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        col = GetComponent<Collider>();
        manager = Object.FindAnyObjectByType<WorldSwap>();

        if (worldType == WorldType.Red)
            manager.redObjects.Add(this);
        else
            manager.blueObjects.Add(this);
    }

    // Called by WorldSwap
    public void SetState(bool active)
    {
        if (col != null)
            col.enabled = active;

        if (rb != null)
            rb.useGravity = active;  // disable gravity when ghost

        if (meshRenderer != null)
        {
            meshRenderer.enabled = true;

            // Only works if your material uses a shader that supports alpha
            Color c = meshRenderer.material.color;
            c.a = active ? 1f : 0.25f;
            meshRenderer.material.color = c;
        }
    }
}
