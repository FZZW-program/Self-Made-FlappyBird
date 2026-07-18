using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class audiomanager : MonoBehaviour
{
    public static audiomanager instance {  get; private set; }
    public bool isShader = true;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    //播放音乐，循环播放
    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    //播放音效
    public void PlaysfxMusic(AudioClip clip)
    {
        sfxSource.clip = clip;
        sfxSource.Play();
    }

    //设置音乐音量大小
    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    //设置音效音量大小
    public void SetSFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }

    //关闭音乐
    public void StopMusic()
    {
        musicSource.Stop();
    }
}