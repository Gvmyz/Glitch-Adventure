using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class CombatSpawner : Singleton<CombatSpawner> {
    public event EventHandler<string> NewWaveSpawning;
    public static event Action OnSpawnerCreated;
    
    [Header("Spawn Settings")] 
    [SerializeField] private GameObject skeletonPrefab;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform spawnZone;
    [SerializeField] private int skeletonPerWave = 4;
    [SerializeField] private float waveDelays = 30f;

    /*[Header("Difficulty Scaling")] [SerializeField]
    private float healthMultiplier = 1.1f;
    [SerializeField] private float damageMultiplier = 1.1f;*/
    
    private int currentWave = 1;
    private BoxCollider2D zone;
    
    private Coroutine test;


    private void Start() {
        OnSpawnerCreated?.Invoke();
        
        if (spawnZone == null) return;
        zone = spawnZone.GetComponent<BoxCollider2D>();
        if (zone == null) return;
        StartCoroutine(WaveManager());
    }

    private IEnumerator WaveManager() {
        test = StartCoroutine(SpawnWaveRoutine());
        yield return new WaitForSeconds(waveDelays);
    }
    
    

    private IEnumerator SpawnWaveRoutine() {
        NewWaveSpawning?.Invoke(this, $"Spawning Wave: {currentWave}");
        SpawnSkeletonWave();
        PossiblySpawnBoss();
        
        currentWave++;
        yield return new WaitForSeconds(waveDelays);
        StartCoroutine(SpawnWaveRoutine());
    }

    private void PossiblySpawnBoss() {
        if (currentWave % 5 == 0) {
            SpawnBoss();
        }
    }

    private void SpawnSkeletonWave() {
        for (int i = 0; i < skeletonPerWave; i++) {
            SpawnSkeleton();
        }
    }
    
    
    // TOdo: Spawn coroutine which shows X and then after 1s spawns it
    // Wave Coroutine which calls the main manager to start again => Show wave x coroutine (1s) and then other... 

    private void SpawnSkeleton() {
        Vector2 spawnPosition = GetRandomSpawnPosition();
        GameObject skeleton = Instantiate(skeletonPrefab, spawnPosition, Quaternion.identity);
        
        /*
         * GameObject skeleton = Instantiate(skeletonPrefab, spawnPos, Quaternion.identity);

        // Scale skeleton stats
        Skeleton skeletonScript = skeleton.GetComponent<Skeleton>();
        if (skeletonScript != null) {
            skeletonScript.ScaleStats(currentWave, healthMultiplier, damageMultiplier, speedMultiplier);
        }
         */
    }

    private void SpawnBoss() {
        Vector2 spawnPosition = GetRandomSpawnPosition();
        GameObject boss = Instantiate(bossPrefab, spawnPosition, Quaternion.identity);
    }


    Vector2 GetRandomSpawnPosition() {
        Vector2 halfZoneSize = zone.size / 2; 
        var res = new Vector2(
            Random.Range(transform.position.x - halfZoneSize.x, transform.position.x + halfZoneSize.x),
            Random.Range(transform.position.y - halfZoneSize.y, transform.position.y + halfZoneSize.y)
            );
        return res;
    }

    private void OnEnable() {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable() {
        print("Combat Spawner Disabled");
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        print("Scene loaded...");
        if (scene.name != Constants.CHALL3_SCENE) {
            Destroy(gameObject);
        }
    }
}
