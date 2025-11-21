using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("BGM")]
    public AudioClip background;

    [Header("Gun")]
    public AudioClip shoot;
    public AudioClip reload;

    [Header("Sword")]
    public AudioClip sword;

    [Header("Death")]
    public AudioClip playerDeath;
    public AudioClip enemyDeath;

    [Header("Ability Casting")]
    public AudioClip skillHealCast;
    public AudioClip ultimateCast;

    public AudioClip cooldown;


    public static AudioManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    public void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

}
