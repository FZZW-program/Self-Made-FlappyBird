using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class volumesetting : MonoBehaviour
{
    [SerializeField] private float musicVolume;
    [SerializeField] private float SFXVolume;
    [SerializeField] private Image SFX;
    [SerializeField] private Image Music;
    private audiomanager audiomanager;

    public void Start()
    {
        musicVolume = playerprefsmanager.VolumeMusic;
        SFXVolume = playerprefsmanager.VolumeEffect;
        audiomanager.instance.SetMusicVolume(musicVolume);
        audiomanager.instance.SetSFXVolume(SFXVolume);
    }

    //保存音乐和音效的音量
    public void SaveVolume()
    {
        playerprefsmanager.VolumeMusic = musicVolume;
        playerprefsmanager.VolumeEffect = SFXVolume;
        PlayerPrefs.Save();
    }

    //音乐音量添加
    public void AddMusicVolume()
    {
        if (musicVolume < 1)
        {
            musicVolume += 0.1f;
            audiomanager.instance.SetMusicVolume(musicVolume);
        }
    }

    //音乐音量减少
    public void RemoveMusicVolume()
    {
        if (musicVolume > 0)
        {
            musicVolume -= 0.1f;
            audiomanager.instance.SetMusicVolume(musicVolume);
        }
    }

    //音乐UI图标显示
    public void MusicUIImage()
    {
        Music.fillAmount = musicVolume;
    }

    //音效音量添加
    public void AddSFXVolume()
    {
        if (SFXVolume < 1)
        {
            SFXVolume += 0.1f;
            audiomanager.instance.SetSFXVolume(SFXVolume);
        }
    }

    //音效音量减少
    public void RemoveSFXVolume()
    {
        if (SFXVolume > 0)
        {
            SFXVolume -= 0.1f;
            audiomanager.instance.SetSFXVolume(SFXVolume);
        }
    }

    //音效UI图标显示
    public void SFXUIImage()
    {
        SFX.fillAmount = SFXVolume;
    }
}
