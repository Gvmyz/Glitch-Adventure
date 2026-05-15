using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject greenBar;
    private IHealthSystem healthSystem;
    public void SetupHealthBar(IHealthSystem healthSystem) {
        this.healthSystem = healthSystem;
        healthSystem.HealthChanged += HealthSystemOnOnHealthChanged;
    }

    private void HealthSystemOnOnHealthChanged(object sender, float healthPercentage) {
        print("Health percentage: " + healthPercentage);
        print(sender.GetType());
        greenBar.transform.localScale = new Vector3(healthPercentage, 1);
    }
}
