using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSource : MonoBehaviour
{
    private float damageAmount;
    private bool destroyOnHit;

    private void Start() {
        MonoBehaviour currentWeapon = ActiveWeapon.Instance.CurrentActiveWeapon;
        WeaponInfo weaponInfo = (currentWeapon as IWeapon).GetWeaponInfo();
        damageAmount = weaponInfo.WeaponDamage;
        destroyOnHit = weaponInfo.DestroyOnHit;
    }

    // Todo: Should be changed or actually could be used for player damage detection
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.layer == LayerMask.NameToLayer(Constants.DAMAGEABLE_LAYER_NAME)) {
            HealthSystem healthSystem = collision.GetComponentInParent<HealthSystem>();
            if (healthSystem && healthSystem is EnemyHealthSystem) {
                healthSystem.TakeDamage(Player.Instance.transform, damageAmount);
                if (destroyOnHit) {
                    Destroy(gameObject);
                }
            }
        }
    }
}
