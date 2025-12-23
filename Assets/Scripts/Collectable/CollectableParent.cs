using UnityEngine;

public abstract class CollectableParent : MonoBehaviour
{
    protected virtual void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        OnCollected(other.gameObject);
    }

    // Each collectable MUST define what happens on collect
    protected abstract void OnCollected(GameObject player);
}
