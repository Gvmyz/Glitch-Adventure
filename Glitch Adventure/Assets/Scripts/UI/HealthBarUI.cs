using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour {
    [SerializeField] private Image healthFillImage;
    [SerializeField] private HealthSystem healthSystem;

    private void OnEnable() {
        healthSystem.HealthChanged += HealthSystemOnHealthChanged;
    }

    private void HealthSystemOnHealthChanged(object sender, float newHealthPercentage) {
        healthFillImage.fillAmount = newHealthPercentage;
        if (newHealthPercentage <= 0f) {
            print("Health UI IS DEAD");
            // UI SHOW DEATH SCREEN!
        }
    }

    private void OnDisable() {
        healthSystem.HealthChanged -= HealthSystemOnHealthChanged;
    }
}
