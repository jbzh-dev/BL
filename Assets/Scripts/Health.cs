using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int startingHealth = 100;

    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }

    private void Awake()
    {
        MaxHealth = startingHealth;
        CurrentHealth = startingHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);
    }
}
