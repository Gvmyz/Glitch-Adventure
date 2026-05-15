using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "New Weapon")]
public class WeaponInfo : ScriptableObject
{
    public GameObject Prefab;
    public float WeaponDamage;
    public float WeaponCooldown;
    public float WeaponRange;
    public bool DestroyOnHit;
}
