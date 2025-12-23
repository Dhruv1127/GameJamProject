using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 1f;
    public float respawnTime = 3f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 rotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        rotation = transform.eulerAngles;
        rb.isKinematic = true;
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
            Invoke(nameof(Fall), fallDelay);
    }

    void Fall()
    {
        rb.isKinematic = false;
        Invoke(nameof(Respawn), respawnTime);
    }

    void Respawn()
    {
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        transform.position = startPosition;
        transform.eulerAngles = rotation;
    }

}
