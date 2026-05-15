using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BossPriest : Enemy {
    [SerializeField] private float timeBetweenHealingTicks = 0.2f;
    [SerializeField] private GameObject healingEffect;
    [SerializeField] private FlagPanelInteraction flagPanel;
    
    private enum State {
        Idle,
        Attacking
    }

    private bool isHealing = false;
    private State state;
    private ParticleSystem particleSystem;

    protected override void Awake() {
        base.Awake();
        particleSystem = healingEffect.GetComponent<ParticleSystem>();
    }

    protected override void Start() {
        base.Start();
        state = State.Idle;
        StartCoroutine(StateMachine());
    }
    
    protected override void HealthSystemOnHealthChanged(object sender, float healthPercentageLeft) {
        if (healthPercentageLeft <= 0.5f) {
            healthSystem.Heal(healthSystem.MaxHealth - healthSystem.CurrentHealth);
            if (particleSystem != null) {
                particleSystem.Play();
            } 
        }
        base.HealthSystemOnHealthChanged(sender, healthPercentageLeft);
    }

    private IEnumerator StateMachine() {
        while (true) {
            switch (state) {
                case State.Idle:
                    yield return StartCoroutine(IdleRoutine());
                    break;
                case State.Attacking:
                    yield return StartCoroutine(AttackingRoutine());
                    break;
            }
        }
    }

    private IEnumerator IdleRoutine() {
        while (state == State.Idle) {
            if (IsPlayerInDetectionRange()) {
                state = State.Attacking;
                yield break;
            }
            yield return null;
        } 
    }

    private IEnumerator AttackingRoutine() {
        while (state == State.Attacking) {
            if (!IsPlayerInDetectionRange()) {
                state = State.Idle;
                yield break;
            }
            if (target) {
                Attack();
            }
            yield return null;
        }
    }

    protected override void Attack() {
        if (!CanAttack()) return;
        SFXAudioManager.Instance.BossPriestAttackSound();
        isAttacking = true;
        weapon.Attack();
        StartCoroutine(TimeBetweenAttacksRoutine());
    }

    protected override void Die() {
        base.Die();
        SFXAudioManager.Instance.VictorySound();
        if (flagPanel == null) return;
        flagPanel.gameObject.SetActive(true);
        _ = UDPClientSender.Instance.KillBossPacket();
    }
}