using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private List<AudioClip> ambientAudioClips = new();
    [SerializeField] private List<AudioClip> actionAudioSounds = new();
    
    private AudioSource audioSource;
    private string currentSceneName;

    private Coroutine trackCoroutine;

    private void Start() {
        audioSource = gameObject.GetComponent<AudioSource>();
        SceneManager.sceneLoaded += SceneManagerOnsceneLoaded;
        currentSceneName = SceneManager.GetActiveScene().name;
        PlayRandomTrack();
    }

    private void OnDestroy() {
        SceneManager.sceneLoaded -= SceneManagerOnsceneLoaded;
    }

    private void SceneManagerOnsceneLoaded(Scene arg0, LoadSceneMode arg1) {
        currentSceneName = arg0.name;
        StopAndPlayNewTrack();
    }

    private void StopAndPlayNewTrack() {
        // if (!currentSceneName.Equals(Constants.CHALL1_SCENE) || trackCoroutine == null) return;
        StopCoroutine(trackCoroutine);
        trackCoroutine = null;
        audioSource.Stop();
        PlayRandomTrack();
    }

    private void PlayRandomTrack() {
        audioSource.clip = GetSceneDependentClip();
        audioSource.Play();
        trackCoroutine = StartCoroutine(LaunchTrackAgain(audioSource.clip.length));
    }

    private IEnumerator LaunchTrackAgain(float audioLength) {
        yield return new WaitForSeconds(audioLength);
        PlayRandomTrack();
    }

    private AudioClip GetSceneDependentClip() {
        return currentSceneName.Equals(Constants.CHALL1_SCENE) || currentSceneName.Equals(Constants.CHALL3_SCENE)
            ? actionAudioSounds[Random.Range(0, actionAudioSounds.Count)]
            : ambientAudioClips[Random.Range(0, ambientAudioClips.Count)];
    }
}
