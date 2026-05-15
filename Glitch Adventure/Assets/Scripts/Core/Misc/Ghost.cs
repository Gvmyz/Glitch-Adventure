

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class Ghost : Singleton<Ghost> {
    [SerializeField] private Light2D light;
    [SerializeField] private float switchedOnLightIntensity = 3f;

    private Coroutine currentMoveRoutine;
    
    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == Constants.CHALL3_SCENE)
        {
            StopAllCoroutines();
            Destroy(gameObject); 
        }
    }
    
    private void Start() {
        StartCoroutine(ChangeLightRoutine());
    }

    public void SetIt(Vector2 pos) {
        if (currentMoveRoutine != null) {
            StopCoroutine(currentMoveRoutine);
        }
        currentMoveRoutine = StartCoroutine(MoveIt(pos));
    }
    
    private IEnumerator ChangeLightRoutine() {
        yield return new WaitForSeconds(Constants.GHOST_DELAY_MS/1000f);
        light.intensity = light.intensity > 0 ? 0f : switchedOnLightIntensity;
        StartCoroutine(ChangeLightRoutine());
    }
    
    private IEnumerator MoveIt(Vector2 pos) {
        Vector2 velocity = Vector2.zero;
        float smoothTime = Constants.GHOST_DELAY_MS/1000f;

        while ((pos - (Vector2)transform.position).sqrMagnitude > 0.01f) {
            transform.position = Vector2.SmoothDamp(transform.position, pos, ref velocity, smoothTime);
            yield return null;
        }
        
        transform.position = pos;
        currentMoveRoutine = null;
    }
}