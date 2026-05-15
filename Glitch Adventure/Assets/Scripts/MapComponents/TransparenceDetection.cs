using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TransparenceDetection : MonoBehaviour
{
    [Range(0, 1)]
    [SerializeField] private float transparencyAmount = .8f;
    [SerializeField] private float fadeTime = .4f;

    public bool IsPlayerInside => isPlayerInside;

    private SpriteRenderer spriteRenderer;
    private Tilemap tilemap;
    private bool isPlayerInside;

    private void Awake() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        tilemap = GetComponent<Tilemap>();
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.GetComponent<Player>() != null) {
            if (tilemap) {
                StartCoroutine(FadeRoutine(tilemap.color.a, transparencyAmount));
                print("setting player inside");
                isPlayerInside = true;
            } else {
                StartCoroutine(FadeRoutine(spriteRenderer.color.a, transparencyAmount));
                isPlayerInside = true;
                print("setting player inside");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.gameObject.GetComponent<Player>() != null) {
            if (tilemap) {
                StartCoroutine(FadeRoutine(tilemap.color.a, 1f));
                isPlayerInside = false;
                print("setting player OUTSIDE");
            } else {
                StartCoroutine(FadeRoutine(spriteRenderer.color.a, 1f));
                isPlayerInside = false;
                print("setting player OUTSIDE");
            }
        }
    }

    private IEnumerator FadeRoutine(float startAlpha, float targetAlpha) {
        float elapsedTime = 0;
        while (elapsedTime < fadeTime) {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeTime);
            if (tilemap) {
                tilemap.color = new Color(tilemap.color.r, tilemap.color.g, tilemap.color.b, newAlpha);
            } else {
                spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, newAlpha);
            }
            yield return null;
        }
    }
}
