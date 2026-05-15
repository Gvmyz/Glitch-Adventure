using System;
using System.Collections;
using UnityEngine;

public class PlayerHealthSystem : HealthSystem {
    public event EventHandler<float> OnDamageTakenHandler;
    public event EventHandler DeathHandler;

    protected override void OnDamageApplied(float damageDuration) {
        base.OnDamageApplied(damageDuration);
        SFXAudioManager.Instance.PlayerHitSound();
        ScreenShakeManager.Instance.ShakeScreen();
        OnDamageTakenHandler?.Invoke(this, damageDuration);
    }
    
    protected override void DetectDeath() {
        base.DetectDeath();
        if (isDead) {
            SFXAudioManager.Instance.DeathSound();
            DeathHandler?.Invoke(this, EventArgs.Empty);
        }
    }
} 