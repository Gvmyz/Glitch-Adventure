using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossInstantiator : MonoBehaviour {
    [SerializeField] private GameObject boss;
    // [SerializeField] private Transform instantiationPosition;

    private GameObject spawnedBoss;
    
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.tag == "Player" && !boss.activeInHierarchy) {
            // spawnedBoss = Instantiate(bossPrefab, instantiationPosition.position, Quaternion.identity);
            boss.SetActive(true);
        }
    }
}
