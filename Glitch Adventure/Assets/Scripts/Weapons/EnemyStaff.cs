using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStaff : MonoBehaviour, IWeapon {
    [SerializeField] private WeaponInfo weaponInfo;
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform projectileSpawn;
    [SerializeField] private int burstCount = 3;
    [SerializeField] private float bulletMoveSpeed = 8f;
    [SerializeField] private float timeBetweenBulletsInSeconds = 0.3f;

    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    public void Attack() {
        animator.SetTrigger(Constants.ATTACK_ANIMATION_HASH);
        // StartCoroutine(ShootRoutine());
    }

    // Is targeting the player, if want to set more generic:
    // Create a Attack(Vector2 direction) is IWeapon and do the coroutine in bossPriest
    private IEnumerator ShootRoutine() {
        for (int i = 0; i < burstCount; i++) {
            Vector2 targetDirection = Player.Instance.transform.position - projectileSpawn.position;
            GameObject newBullet = Instantiate(projectile, projectileSpawn.position, Quaternion.identity);
            newBullet.transform.right = targetDirection;
            if (newBullet.TryGetComponent(out Projectile bulletProjectile)) {
                bulletProjectile.UpdateMoveSpeed(bulletMoveSpeed);
            }
            yield return new WaitForSeconds(timeBetweenBulletsInSeconds);
        }
    }
    
    public WeaponInfo GetWeaponInfo() {
        return weaponInfo;
    }
}
