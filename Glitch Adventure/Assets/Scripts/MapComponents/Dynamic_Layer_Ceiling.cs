using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Dynamic_Layer_Ceiling : MonoBehaviour
{
    private Tilemap tilemap;
    private TransparenceDetection detection;
    private TilemapRenderer tilemapRenderer;

    private SpriteRenderer weaponRenderer;
    private bool isSwordInside;

    /*
     * Might be useful if optimizing the look:
     
     When is the Position Check Useful?

    If you need to check the player�s position relative to specific tiles in the Tilemap, 
    you�d need to get those tile positions individually (using CellToWorld or similar methods).

    If you simply need a general vertical area check, 
    a trigger collider covering the desired area on the Tilemap could give you a more meaningful boundary check.
    */

    private void Awake() {
        tilemap = GetComponent<Tilemap>();
        detection = GetComponent<TransparenceDetection>();
        tilemapRenderer = tilemap.GetComponent<TilemapRenderer>();
    }

    private void Update() {
        if (weaponRenderer) {
            UpdateSortingOrder(weaponRenderer);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.GetComponent<IWeapon>() != null) {
            weaponRenderer = collision.GetComponent<SpriteRenderer>();
            UpdateSortingOrder(weaponRenderer);
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.gameObject.GetComponent<IWeapon>() != null) {
            weaponRenderer = collision.GetComponent<SpriteRenderer>();
            UpdateSortingOrder(weaponRenderer);
        }
    }

    private void UpdateSortingOrder(SpriteRenderer weaponRenderer) {
        if (weaponRenderer != null) {
            if (!detection.IsPlayerInside) { // Player.Instance.transform.position.y < this.transform.position.y && 
                weaponRenderer.sortingOrder = tilemapRenderer.sortingOrder + 1;
            } else {
                // -2 to be under the foreground and thus not getting over the wall.
                weaponRenderer.sortingOrder = tilemapRenderer.sortingOrder - 2;
            }
        }
    }
}
