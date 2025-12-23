using UnityEngine;

public class Hit : MonoBehaviour
{
    public float knockbackForce = 10f;
    public float upwardForce = 4f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Direction from bar ? player
                Vector3 direction = (other.transform.position - transform.position).normalized;
                direction.y = 0.2f; // Add slight vertical lift

                rb.linearVelocity = Vector3.zero; // Reset velocity for consistent knockback
                rb.AddForce(direction * knockbackForce + Vector3.up * upwardForce, ForceMode.Impulse);
            }
        }
    }
}
