using UnityEngine;

public class Playerhealth : MonoBehaviour
{
    [SerializeField][Range(0, 5)]private int maxHealth = 3;
    [SerializeField] private int currentHealth;

    public int CurrentHealth
    {
        get => currentHealth;            // Getter
        private set                      // Setter (restricted)
        {
            currentHealth = Mathf.Clamp(value, 0, maxHealth);
        }
    }

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth -= amount;
    }
}
