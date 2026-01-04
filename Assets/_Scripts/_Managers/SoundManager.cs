using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour {

    

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("SFX Volume")]
    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [Header("Music Volume")]
    [Range(0f, 1f)]
    public float musicVolume = 1f;

    [Header("UI Sounds")]
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip equipSlot;

    public static SoundManager Instance;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip) {
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlaySFX(AudioClip[] clips) {
        sfxSource.PlayOneShot(clips[Random.Range(0, clips.Length)], sfxVolume);
    }

    public void PlayUIButtonClick() {
        sfxSource.PlayOneShot(buttonClick, sfxVolume);
    }

    public void PlayUISlotEquipped() {
        sfxSource.PlayOneShot(equipSlot, sfxVolume);
    }



    //private void OnDestroy() {
    //    if (Instance == this) {
    //        Instance = null;
    //    }
    //}
}
