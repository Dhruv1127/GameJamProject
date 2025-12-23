using UnityEngine;

public class DisapperingPlatform : MonoBehaviour
{
    public float disappearDelay = 1f;
    public float reappearDelay = 3f;

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
            Invoke(nameof(Disappear), disappearDelay);
    }

    void Disappear()
    {
        gameObject.SetActive(false);
        Invoke(nameof(Reappear), reappearDelay);
    }

    void Reappear()
    {
        gameObject.SetActive(true);
    }
}