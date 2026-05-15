using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bow : MonoBehaviour, IWeapon
{
    [SerializeField] private WeaponInfo weaponInfo;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform arrowSpawnPoint;
    

    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    public void Attack() {
        SFXAudioManager.Instance.ArrowShotSound();
        animator.SetTrigger(Constants.FIRE_ANIMATION_HASH);
        GameObject newArrow = Instantiate(arrowPrefab, arrowSpawnPoint.position, ActiveWeapon.Instance.transform.rotation);
    }

    public WeaponInfo GetWeaponInfo() {
        return weaponInfo;
    }
}
