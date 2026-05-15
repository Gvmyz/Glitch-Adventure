using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ActiveWeapon : Singleton<ActiveWeapon> {
    public MonoBehaviour CurrentActiveWeapon { get; private set; }

    private PlayerControls controls;

    private float attackCooldown;
    private bool attackButtonDown, isAttacking = false;

    private void Awake() {
        base.Awake();
        controls = new PlayerControls();
    }

    private void OnEnable() {
        controls.Enable();
    }

    private void Start() {
        SetEventTriggers();
        AttackCooldown();
    }

    private void SetEventTriggers() {
        controls.Combat.Attack.started += _ => AttackStarted();
        controls.Combat.Attack.canceled += _ => AttackCanceled();
    }
    
    private void Update() {
        Attack();
    }
    
    private void Attack() {
        if (attackButtonDown) {
            if (!CanAttack()) return;
            isAttacking = true;
            AttackCooldown();
            (CurrentActiveWeapon as IWeapon).Attack();   
        }
    }

    private bool CanAttack() {
        return !isAttacking && CurrentActiveWeapon;
    }

    private void AttackCooldown() {
        StopAllCoroutines();
        StartCoroutine(TimeBetweenAttacksRoutine());
    }

    private IEnumerator TimeBetweenAttacksRoutine() {
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    private void AttackStarted() {
        attackButtonDown = true;
    }

    private void AttackCanceled() {
        attackButtonDown = false;
    }

    public void NewWeapon(MonoBehaviour weapon) {
        CurrentActiveWeapon = weapon;
        attackCooldown = (CurrentActiveWeapon as IWeapon).GetWeaponInfo().WeaponCooldown;
        AttackCooldown();
    }

    public void WeaponNull() {
        CurrentActiveWeapon = null;
    }
}