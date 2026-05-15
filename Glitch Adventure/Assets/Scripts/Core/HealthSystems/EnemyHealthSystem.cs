using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class EnemyHealthSystem : HealthSystem {
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private float hideHealthBarDelay = 5f;
    
    private Coroutine hideHealthBarCoroutine;
    
    protected override void Awake() {
        base.Awake();
        healthBar = GetComponentInChildren<HealthBar>();
    }
    
    private void Start() {
        healthBar.SetupHealthBar(this);
        HideHealthBar();
    }

    public override void TakeDamage(Transform damageSource, float damage) {
        base.TakeDamage(damageSource, damage);
        SFXAudioManager.Instance.HitEnemySound();
        UpdateHealthBar(damage);
    }
    
    private void UpdateHealthBar(float damageAmount) {
        ShowHealthBar();
        if (hideHealthBarCoroutine != null) StopCoroutine(hideHealthBarCoroutine);
        hideHealthBarCoroutine = StartCoroutine(HideHealthBarAfterDelayRoutine());
    }
    
    protected override void DetectDeath() {
        base.DetectDeath();
        if (isDead) {
            HideHealthBar();
        }
    }
    
    private void ShowHealthBar() {
        healthBar.gameObject.SetActive(true);
    }

    private void HideHealthBar() {
        healthBar.gameObject.SetActive(false);
    }

    private IEnumerator HideHealthBarAfterDelayRoutine() {
        yield return new WaitForSeconds(hideHealthBarDelay);
        HideHealthBar();
    }
}
