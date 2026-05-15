using System;
using UnityEngine;

// Todo: Abstract Weapon
public class Axe : MonoBehaviour, IWeapon {
    [SerializeField] private WeaponInfo weaponInfo;
    [SerializeField] private GameObject hitbox;
    [SerializeField] private GameObject scrapingVFX;
    
    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    public void Attack() {
        // animator.SetTrigger(Constants.ATTACK_ANIMATION_HASH);
    }

    public WeaponInfo GetWeaponInfo() {
        return weaponInfo;
    }
    
    public void EnableHitbox() {
        hitbox.gameObject.SetActive(true);
    }

    public void DisableHitbox() {
        hitbox.gameObject.SetActive(false);
    }
    
    public void EnableVFX() {
        scrapingVFX.SetActive(true);
    }

    public void DisableVFX() {
        scrapingVFX.SetActive(false);
    }
}