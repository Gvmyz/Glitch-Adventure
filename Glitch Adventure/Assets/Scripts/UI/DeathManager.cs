using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathManager : MonoBehaviour
{
    [SerializeField] private PlayerHealthSystem playerHealthSystem;
    [SerializeField] private GameObject deathScreen;

    private void Start() {
        playerHealthSystem.DeathHandler += PlayerHealthSystemOnDeathHandler;
    }

    private void PlayerHealthSystemOnDeathHandler(object sender, EventArgs e) {
        Time.timeScale = 0f;
        deathScreen.SetActive(true);
    }
    
    public void LoadMainMenu() {
        print("LoadMainMenu");
        Time.timeScale = 1f;
        DestroyInstances();
        Destroy(gameObject);
        SceneManager.LoadScene("Menu");
    }
    
    private void DestroyInstances() {
        if (Player.Instance != null) {
            Player.Instance.DisablePlayerControls();
            Destroy(Player.Instance.gameObject);
        }
        if (Ghost.Instance != null) Destroy(Ghost.Instance.gameObject);
        if (CombatSpawner.Instance != null) Destroy(CombatSpawner.Instance.gameObject);
    }
    
    
}
