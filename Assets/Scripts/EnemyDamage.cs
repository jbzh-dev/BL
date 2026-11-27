using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Health playerHealth = collision.gameObject.GetComponentInParent<Health>();
        if (playerHealth != null)
            playerHealth.TakeDamage(damage);
    }
}
