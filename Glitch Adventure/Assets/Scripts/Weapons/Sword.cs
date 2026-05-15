using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Sword : MonoBehaviour, IWeapon {
    [SerializeField] private WeaponInfo weaponInfo;
    [SerializeField] private GameObject slashPrefab;

    private Transform slashAnimSpawnPoint;
    private Transform weaponCollider;
    private Animator animator;
    private GameObject slashAnim;

    private bool isSwordUp;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Start() {
        weaponCollider = Player.Instance.GetWeaponCollider();
        slashAnimSpawnPoint = GameObject.Find("SlashSpawnPoint").transform;
    }

    private void Update() {
        UpdateSwordWithMouse();
    }

    public void Attack() {
        animator.SetTrigger("Attack");
        SFXAudioManager.Instance.SlashSound();
        isSwordUp = !isSwordUp;
        weaponCollider.gameObject.SetActive(true);

        slashAnim = Instantiate(slashPrefab, slashAnimSpawnPoint.transform.position, Quaternion.identity);

        // Need to set the parent to activeWeapon as without: wouldn't move with player, with sword: would rotate with sword => bad
        slashAnim.transform.parent = this.transform.parent;
    }

    private void FinishedAttackAnimEvent() {
        weaponCollider.gameObject.SetActive(false);
    }

    public WeaponInfo GetWeaponInfo() {
        return weaponInfo;
    }

    // Making it more reactive to the mouse movement
    private void UpdateSwordWithMouse() {
        Vector3 playerPos = Camera.main.WorldToScreenPoint(Player.Instance.transform.position);
        Vector3 mousePosition = Input.mousePosition;

        float angle = Mathf.Atan2(mousePosition.y, mousePosition.x) * Mathf.Rad2Deg;
        if (mousePosition.x > playerPos.x) {
            ActiveWeapon.Instance.transform.rotation = Quaternion.Euler(0, 0, angle);
            weaponCollider.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else {
            ActiveWeapon.Instance.transform.rotation = Quaternion.Euler(0, -180, angle);
            weaponCollider.transform.rotation = Quaternion.Euler(0, -180, 0);
        }
    }

    // Anim events triggered when attacking from the animation
    private void SwingDownFlipAnimEvent() {
        slashAnim.transform.rotation = Quaternion.Euler(0, 0, 0);
        if (Player.Instance.FacingLeft) {
            slashAnim.GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    private void SwingUpFlipAnimEvent() {
        slashAnim.transform.rotation = Quaternion.Euler(-180f, 0, 0);
        if (Player.Instance.FacingLeft) {
            slashAnim.GetComponent<SpriteRenderer>().flipX = true;
        }
    }
}
