using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveInventory : MonoBehaviour
{
    private int activeSlotIndex = 0;
    private PlayerControls playerControls;

    private void Awake() {
        playerControls = new PlayerControls();
    }

    private void Start() {
        playerControls.Inventory.Keyboard.performed += ctx => ToggleActiveSlot((int)ctx.ReadValue<float>());

        ToggleActiveSlot(1);
    }

    private void OnEnable() {
        playerControls.Enable();
    }

    private void OnDisable() {
        playerControls.Inventory.Keyboard.performed -= ctx => ToggleActiveSlot((int)ctx.ReadValue<float>());
    }

    private void ToggleActiveSlot(int slotNum) {
        if (this == null) return;
        if (slotNum < 1 || slotNum > 2) return;
        
        int newSlotNumber = slotNum - 1;

        // Get the active UI Image with "0"
        transform.GetChild(activeSlotIndex).GetChild(0).gameObject.SetActive(false);
        activeSlotIndex = newSlotNumber;
        transform.GetChild(newSlotNumber).GetChild(0).gameObject.SetActive(true);

        ChangeActiveWeapon();
    }

    private void ChangeActiveWeapon() {
        if (ActiveWeapon.Instance.CurrentActiveWeapon) {
            Destroy(ActiveWeapon.Instance.CurrentActiveWeapon.gameObject);
        }

        if (transform.GetChild(activeSlotIndex).GetComponentInChildren<InventorySlot>().GetWeaponInfo() == null) {
            ActiveWeapon.Instance.WeaponNull();
        }

        GameObject weaponToSpawn = transform.GetChild(activeSlotIndex).GetComponentInChildren<InventorySlot>().GetWeaponInfo().Prefab;
        GameObject newWeapon = Instantiate(weaponToSpawn, ActiveWeapon.Instance.transform.position, Quaternion.identity);

        ActiveWeapon.Instance.transform.rotation = Quaternion.Euler(0, 0, 0);

        // Set the parent to ActiveWeapon to allow following
        newWeapon.transform.parent = ActiveWeapon.Instance.transform;
        ActiveWeapon.Instance.NewWeapon(newWeapon.GetComponent<MonoBehaviour>());
    }
}
