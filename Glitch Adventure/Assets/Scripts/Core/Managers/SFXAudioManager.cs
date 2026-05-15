using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXAudioManager : Singleton<SFXAudioManager> {
    [SerializeField] private AudioClip slashSound;
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip teleportSound;
    [SerializeField] private AudioClip hitEnemySound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip pauseStartSound;
    [SerializeField] private AudioClip pauseStopSound;
    [SerializeField] private AudioClip healSound;
    [SerializeField] private AudioClip priestAttackSound;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip playerHitSound;
    [SerializeField] private AudioClip arrowShot;
    [SerializeField] private AudioClip breakingGlassSound;
    [SerializeField] private AudioClip breakingWoodSound;
    
    
    private AudioSource audioSource;
    
    private void Start() {
        audioSource = GetComponent<AudioSource>();
    }

    public void PauseStartSound() {
        audioSource.PlayOneShot(pauseStartSound);
    }

    public void PauseStopSound() {
        audioSource.PlayOneShot(pauseStopSound);
    }

    public void SlashSound() {
        audioSource.PlayOneShot(slashSound);
    }

    public void DashSound() {
        audioSource.PlayOneShot(dashSound);
    }

    public void HoverSound() {
        audioSource.PlayOneShot(hoverSound, 0.1f);
    }

    public void ClickSound() {
        audioSource.PlayOneShot(clickSound);
    }

    public void TeleportSound() {
        audioSource.PlayOneShot(teleportSound);
    }

    public void ArrowShotSound() {
        audioSource.PlayOneShot(arrowShot);
    }

    public void HealSound() {
        audioSource.PlayOneShot(healSound);
    }

    public void DeathSound() {
        audioSource.PlayOneShot(deathSound);
    }

    public void HitEnemySound() {
        audioSource.PlayOneShot(hitEnemySound);
    }

    public void PlayerHitSound() {
        audioSource.PlayOneShot(playerHitSound);
    }

    public void VictorySound() {
        audioSource.PlayOneShot(successSound);
    }

    public void BossPriestAttackSound() {
        audioSource.PlayOneShot(priestAttackSound);
    }
    
    public void BreakingGlassSound() {
        audioSource.PlayOneShot(breakingGlassSound);
    }
    
    public void BreakingWoodSound() {
        audioSource.PlayOneShot(breakingWoodSound);
    }
}
