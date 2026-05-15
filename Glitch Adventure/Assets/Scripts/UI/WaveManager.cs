using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaveManager : MonoBehaviour {
    [SerializeField]
    private TextMeshProUGUI waveText;

    /*private void Awake() {
        print("In fcking awake");
        DontDestroyOnLoad(gameObject);
    }*/

    private void Start() {
        if (waveText == null) {
            Debug.LogError("WaveManager: No TMP_Text found!");
        }
        CombatSpawner.OnSpawnerCreated += SubscribeToSpawner;
    }

    private void OnDestroy() {
        CombatSpawner.OnSpawnerCreated -= SubscribeToSpawner;
        if (CombatSpawner.Instance != null) {
            CombatSpawner.Instance.NewWaveSpawning -= InstanceOnNewWaveSpawning;
        }
    }
    

    private void SubscribeToSpawner() {
        if (CombatSpawner.Instance != null) {
            CombatSpawner.Instance.NewWaveSpawning -= InstanceOnNewWaveSpawning;
            CombatSpawner.Instance.NewWaveSpawning += InstanceOnNewWaveSpawning;
        } 
    }

    private void InstanceOnNewWaveSpawning(object sender, string e) {
        StartCoroutine(FadeInAndOutCoroutine(e));
    }

    private IEnumerator FadeInAndOutCoroutine(string message) {
        waveText.text = message;
        waveText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        waveText.gameObject.SetActive(false);
    }
}
