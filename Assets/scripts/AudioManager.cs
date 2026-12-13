using UnityEngine;
using System;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEditor.Experimental.GraphView;

public class AudioManager : MonoBehaviour
{
    public Sound[] musicSound, sfxSounds;

    public static AudioManager instance;

    public AudioSource musicSource, sfxSource;


    void Awake() 
    {
        if(instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if(SceneManager.GetActiveScene().name == "Main Menu" || SceneManager.GetActiveScene().name == "Credits")
            PlayMusic("Menu Theme");
        else if(SceneManager.GetActiveScene().name == "Game")
            PlayMusic("Game Theme");
    }

    public void PlaySfx(string name)
    {
        Sound s =Array.Find(sfxSounds, sound => sound.name == name);
        if(s == null)
        {
            Debug.LogWarning("Nema ti ovog zvuka" + name);
            return;
        }
        sfxSource.clip = s.clip;
        sfxSource.Play();
    }

    public void PlayMusic(string name)
    {
        Sound s =Array.Find(musicSound, sound => sound.name == name);
        if(s == null)
        {
            Debug.LogWarning("Nema ti ovog zvuka" + name);
            return;
        }
        musicSource.clip = s.clip;
        musicSource.Play();
    }

    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }
    public void SfxVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}
