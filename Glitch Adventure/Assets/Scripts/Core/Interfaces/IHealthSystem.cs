using System;
using UnityEngine;

public interface IHealthSystem {
    float CurrentHealth { get; }
    float MaxHealth { get; }
    void TakeDamage(Transform damageource, float amount);
    void Heal(float amount);
    event EventHandler<float> HealthChanged;
}