using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : Singleton<PauseManager>
{
    [SerializeField] private GameObject pausePanel;
    
    
    private PlayerControls playerControls;
    private bool isPaused = false;

    private void Awake() {
        playerControls = new PlayerControls();
    }

    private void OnEnable() {
        playerControls.Enable();
        playerControls.Pause.Pause.performed += _ => TogglePause();
    }

    private void OnDisable() {
        playerControls.Pause.Pause.performed -= _ => TogglePause();
        playerControls.Disable();
    }

    private void TogglePause() {
        print("Toggline");
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    private void PauseGame() {
        SFXAudioManager.Instance.PauseStartSound();
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        isPaused = true;
    }

    public void ResumeGame() {
        print("ResumeGame");
        SFXAudioManager.Instance.PauseStopSound();
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        isPaused = false;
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
