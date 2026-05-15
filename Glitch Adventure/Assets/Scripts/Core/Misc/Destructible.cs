using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour {
    [SerializeField] private GameObject destroyVFX;
    [SerializeField] private bool isGlass;

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.GetComponent<DamageSource>()) {
            if (isGlass) {
                SFXAudioManager.Instance.BreakingGlassSound();   
            }
            else {
                SFXAudioManager.Instance.BreakingWoodSound();
            }
            Instantiate(destroyVFX, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
