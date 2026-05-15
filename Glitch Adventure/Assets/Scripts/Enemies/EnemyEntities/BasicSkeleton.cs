using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BasicSkeleton : Enemy {
    [SerializeField] private float roamSpeed = 1f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float directionChangeInterval = 3f;
    [SerializeField] private GameObject hands;

    private enum State {
        Roaming,
        Chasing
    }

    private State state;
    private Vector3 moveDirection;
    private float moveSpeed;

    protected override void Start() {
        base.Start();
        state = State.Roaming;
        moveSpeed = roamSpeed;
        StartCoroutine(StateMachine());
    }

    private IEnumerator StateMachine() {
        while (true) {
            switch (state) {
                case State.Roaming:
                    yield return StartCoroutine(RoamingRoutine());
                    break;
                case State.Chasing:
                    yield return StartCoroutine(ChasingRoutine());
                    break;
            }
        }
    }

    private IEnumerator RoamingRoutine() {
        while (state == State.Roaming) {
            SetRoamingPosition();
            float roamTimer = directionChangeInterval;

            while (roamTimer >= 0f) {
                roamTimer -= Time.deltaTime;

                if (IsPlayerInDetectionRange()) {
                    state = State.Chasing;
                    moveSpeed = chaseSpeed;
                    // Todo: Set animations values to Constants
                    animator.SetBool("isRunning", true);
                    yield break;
                }
                
                MoveRb();
                yield return null;
            }
        }
    }

    // Make better code => change state => stateMachine in an enemyAI
    private IEnumerator ChasingRoutine() {
        while (state == State.Chasing) {
            if (!IsPlayerInDetectionRange()) {
                state = State.Roaming;
                moveSpeed = roamSpeed;
                // Todo: Set animations values to Constants
                animator.SetBool("isRunning", false);
                yield break;
            }

            if (target) {
                MoveTowardsTarget();
            }
            yield return null;
        }
    }
    
    private void SetAnimationValues() {
        animator.SetFloat("moveX", moveDirection.x);
        animator.SetFloat("moveY", moveDirection.y);
    }

    private void SetRoamingPosition() {
        moveDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f).normalized;
    }
    
    private void MoveTowardsTarget() {
        CheckIfAttackingPlayer();
        moveDirection = (target.position - transform.position).normalized;
        MoveRb();
    }

    private void MoveRb() {
        if (!healthSystem.IsHittable()) return;
        SetAnimationValues();
        if (moveDirection.x < 0f) { 
            transform.rotation = Quaternion.Euler(0f, -180f, 0f);
        } else {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }

        Vector2 direction = moveDirection;
        rb.MovePosition(rb.position + direction * (moveSpeed * Time.deltaTime));
    }

    private void CheckIfAttackingPlayer() {
        float distanceToPlayer2 = Vector2.Distance(transform.position, target.position);
        if (distanceToPlayer2 <= rangeToAttackPlayer) {
            Attack();
        }
    }

    protected override void Attack() {
        if (!CanAttack()) return;
        isAttacking = true;
        animator.SetTrigger(Constants.ATTACK_ANIMATION_HASH);
        // weapon.Attack();
        StartCoroutine(TimeBetweenAttacksRoutine());
    }
    
    
    
    // Animation called functions
    private void ActivateWeaponHitbox() {
        ((Axe)weapon).EnableHitbox();
    }

    private void DisableWeaponHitbox() {
        ((Axe)weapon).DisableHitbox();
    }

    private void EnableAxeVFX() {
        ((Axe)weapon).EnableVFX();
    }

    private void DisableAxeVFX() {
        ((Axe)weapon).DisableVFX();
    }

    protected override void Die() {
        base.Die();
        hands.SetActive(false);
    }
    
}
