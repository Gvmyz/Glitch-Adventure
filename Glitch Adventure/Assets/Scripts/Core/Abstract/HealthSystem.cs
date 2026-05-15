using UnityEngine;
using System;
using System.Collections;

public abstract class HealthSystem : MonoBehaviour, IHealthSystem {
    [SerializeField] protected float maxHealth = 10f;
    protected float currentHealth;
    
    // Todo: Not hardcode this
    float DAMAGE_DURATION = 0.3f;
    float THRUST_FORCE = 700f;
    
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    
    public event EventHandler<float> HealthChanged;

    protected HitFlash hitFlash;
    protected Knockback knockback;
    protected bool isDead = false;
    protected bool canTakeDamage = true;
    protected Animator animator;

    protected virtual void Awake() {
        currentHealth = maxHealth;
        hitFlash = GetComponent<HitFlash>();
        knockback = GetComponent<Knockback>();
        animator = GetComponent<Animator>();
    }

    // Todo: Possibly set the damage duration and knockback thrust
    // Todo: Damage source, thrust, damage duration
    public virtual void TakeDamage(Transform damageSource, float damage) {
        if (!IsHittable()) return;
        canTakeDamage = false;
        currentHealth -= damage;
        HealthChanged?.Invoke(this, GetHealthPercentage());
        knockback.GetKnockedBack(damageSource, THRUST_FORCE, DAMAGE_DURATION);
        StartCoroutine(hitFlash.FlashRoutine(DAMAGE_DURATION));
        StartCoroutine(CheckDetectDeathRoutine(DAMAGE_DURATION));
        OnDamageApplied(DAMAGE_DURATION);
    }

    protected virtual void OnDamageApplied(float damage) {
        // print("Hey");
    }

    public virtual void Heal(float amount) {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        HealthChanged?.Invoke(this, GetHealthPercentage());
    }
    
    protected virtual IEnumerator CheckDetectDeathRoutine(float damageDuration) {
        yield return new WaitForSeconds(damageDuration);
        DetectDeath();
        canTakeDamage = true;
    }
    
    protected virtual void DetectDeath() {
        if (currentHealth <= 0) {
            isDead = true;
        }
    }
    
    public virtual bool IsHittable() {
        return !isDead && canTakeDamage;
    }

    protected float GetHealthPercentage() {
        float healthPercent = currentHealth / maxHealth;
        return Mathf.Clamp01(healthPercent);
    }

    protected void OnDestroy() {
        Destroy(gameObject);
    }

    protected void InvokeHealthChanged() {
        HealthChanged?.Invoke(this, GetHealthPercentage());
    }
}