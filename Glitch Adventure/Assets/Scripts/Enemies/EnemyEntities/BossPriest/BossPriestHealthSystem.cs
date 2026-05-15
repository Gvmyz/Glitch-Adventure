using System.Collections;
using UnityEngine;

public class BossPriestHealthSystem : EnemyHealthSystem {
    [SerializeField] private float healingTime = 1f;
    
    private bool isHealing = false;
    
    public override bool IsHittable() {
        return base.IsHittable() && !isHealing;
    }
    
    public override void Heal(float amount) {
        base.Heal(amount);
        SFXAudioManager.Instance.HealSound();
        isHealing = true;
        StartCoroutine(HealingRoutine());
    }

    private IEnumerator HealingRoutine() {
        yield return new WaitForSeconds(healingTime);
        isHealing = false;
        InvokeHealthChanged();
    }
}