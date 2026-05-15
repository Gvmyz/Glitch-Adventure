using UnityEngine;

public class EnemyDamageSource : MonoBehaviour {
    // Todo: Receive damage from above
    public float attackDamage = 4f;
    
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.layer == LayerMask.NameToLayer(Constants.DAMAGEABLE_LAYER_NAME)) {
            HealthSystem healthSystem = other.GetComponentInParent<HealthSystem>();
            if (healthSystem && healthSystem is PlayerHealthSystem) {
                healthSystem.TakeDamage(transform, attackDamage);
            }
        }
    }        
}