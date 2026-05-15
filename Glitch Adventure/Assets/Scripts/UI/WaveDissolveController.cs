using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaveDissolveController : MonoBehaviour
{
    [SerializeField] private float dissolveSpeed = 2f;
    [ColorUsageAttribute(true, true)]
    [SerializeField] private Color dissolveColor;
    // [SerializeField] private TextMeshProUGUI dissolveText;

    private Material mat;
    private float dissolveAmount = -0.1f; // Start fully dissolved

    private void Awake() {
        // Get all materials in the UI (wave screen + text)
        TMP_Text waveText = GetComponentInChildren<TextMeshProUGUI>();
        mat = waveText.fontMaterial;
    }

    private void Start() {
        CombatSpawner.Instance.NewWaveSpawning += InstanceOnNewWaveSpawning;
    }

    private void InstanceOnNewWaveSpawning(object sender, string e) {
        StartDissolveIn();
    }

    public void StartDissolveIn() {
        gameObject.SetActive(true); // Make sure the UI is visible
        StopAllCoroutines();
        StartCoroutine(DissolveInRoutine());
    }

    /*public void StartDissolveOut() {
        StopAllCoroutines();
        StartCoroutine(DissolveOutRoutine());
    }*/

    private IEnumerator DissolveInRoutine() {
        mat.SetColor("_DissolveColor", dissolveColor);

        dissolveAmount = -0.1f;
        while (dissolveAmount < 1f) {
            dissolveAmount += Time.deltaTime * dissolveSpeed;
            mat.SetFloat("_DissolveAmount", dissolveAmount);
            yield return null;
        }
    }

    /*private IEnumerator DissolveOutRoutine() {
        while (dissolveAmount > -0.1f) {
            dissolveAmount -= Time.deltaTime * dissolveSpeed;
            foreach (var mat in materials) {
                if (mat != null) mat.SetFloat("_DissolveAmount", dissolveAmount);
            }
            yield return null;
        }

        gameObject.SetActive(false); // Hide the wave screen after fade-out
    }*/
}
