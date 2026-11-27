using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image healthBar;

    private void Awake()
    {
        if (healthBar == null)
            healthBar = GetComponent<Image>();
    }

    private void OnValidate()
    {
        if (healthBar == null)
            healthBar = GetComponent<Image>();
    }

    private void Update()
    {
        if (playerHealth == null || healthBar == null)
            return;

        float maxHealth = playerHealth.MaxHealth;
        healthBar.fillAmount = maxHealth > 0f
            ? playerHealth.CurrentHealth / maxHealth
            : 0f;
    }
}
