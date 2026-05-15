using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

public class Portal : MonoBehaviour {
    [SerializeField] private Portal teleportTarget;
    [SerializeField] private float requiredTime = 1f;
    [SerializeField] private Transform teleportPosition;
    [SerializeField] private float teleportCooldown = 2f;
    
    [SerializeField] private float intensityIncrement = 0.5f;
    [SerializeField] private float intensityInterval = 0.1f;
    [SerializeField] private float maxIntensityFactor = 5f;
    
    public Transform TeleportPosition => teleportPosition;
    
    public event EventHandler TeleportOccured;
    
    private float timer = 0f;
    private bool isPlayerInside = false;
    private CircleCollider2D portalCollider;
    private bool canTeleport = true;

    private Renderer portalRenderer;
    private Material portalMaterial;
    private Color baseEmissionColor;

    private Coroutine intensityCoroutine;

    private void Awake() {
        portalCollider = GetComponent<CircleCollider2D>();
        teleportTarget.TeleportOccured += TeleportTargetOnTeleportOccured;
        portalRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (portalRenderer != null) {
            portalMaterial = portalRenderer.material;
            baseEmissionColor = portalMaterial.GetColor("_Color");
        }
    }

    private void TeleportTargetOnTeleportOccured(object sender, EventArgs e) {
        canTeleport = false;
        StartCoroutine(TeleportCooldownRoutine());
    }

    private void Update() {
        if (!canTeleport) return;
        if (portalCollider.OverlapPoint(Player.Instance.StandingPoint.position)) { 
            if (intensityCoroutine == null && portalMaterial != null) {
                intensityCoroutine = StartCoroutine(IncreaseIntensityRoutine());
            }
            timer += Time.deltaTime;
            if (timer >= requiredTime) {
                TeleportPlayer();
                timer = 0f;
            }
        }
        else {
            timer = 0f;
            if (intensityCoroutine != null) {
                StopCoroutine(intensityCoroutine);
                intensityCoroutine = null;
                portalMaterial.SetColor("_Color", baseEmissionColor);
            }
        }
    }

    private void TeleportPlayer() {
        SFXAudioManager.Instance.TeleportSound();
        Player.Instance.transform.position = teleportTarget.TeleportPosition.position;
        TeleportOccured?.Invoke(this, EventArgs.Empty);
        _ = UDPClientSender.Instance.SendTLPPacket(teleportTarget.TeleportPosition.position);
    }

    private IEnumerator IncreaseIntensityRoutine() {
        // Duration for the transition to max intensity (you can adjust this)
        float transitionDuration = 1f;
        float elapsed = 0f;
        float startFactor = 1f;
        float targetFactor = maxIntensityFactor;
    
        // Smoothly increase intensity from startFactor to targetFactor
        while (elapsed < transitionDuration) {
            float currentFactor = Mathf.Lerp(startFactor, targetFactor, elapsed / transitionDuration);
            portalMaterial.SetColor("_Color", baseEmissionColor * currentFactor);
            elapsed += Time.deltaTime;
            yield return null; // Wait a frame
        }
        portalMaterial.SetColor("_Color", baseEmissionColor * targetFactor);

        elapsed = 0f;
        while (elapsed < transitionDuration) {
            float currentFactor = Mathf.Lerp(targetFactor, startFactor, elapsed / transitionDuration);
            portalMaterial.SetColor("_Color", baseEmissionColor * currentFactor);
            elapsed += Time.deltaTime;
            yield return null;
        }
        // Finally, reset to base color.
        portalMaterial.SetColor("_Color", baseEmissionColor);
    }

    private IEnumerator TeleportCooldownRoutine() {
        yield return new WaitForSeconds(teleportCooldown);
        canTeleport = true;
    }
}
