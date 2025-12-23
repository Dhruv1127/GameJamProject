using UnityEngine;

public class Coin : CollectableParent
{
    protected override void OnCollected(GameObject player)
    {
        if (player.CompareTag("Player"))
        {
            GameManager.instance.AddScore(1);
            Destroy(gameObject);
        }
    }
}
