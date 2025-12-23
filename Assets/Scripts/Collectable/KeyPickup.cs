using UnityEngine;

public class KeyPickup : CollectableParent
{
    protected override void OnCollected(GameObject player)
    {
        if (player.TryGetComponent<PlayerKayHolder>(out var keyHolder))
        {
            keyHolder.AddKey();
            Destroy(gameObject);
        }
    }
}
