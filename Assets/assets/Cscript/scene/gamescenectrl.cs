using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gamescenectrl : MonoBehaviour
{
    private audiomanager audiomanager;
    [SerializeField] private AudioClip bgm;
    void Start()
    {
        audiomanager.instance.StopMusic();
        if(bgm != null||audiomanager.instance != null)
        { audiomanager.instance.PlayMusic(bgm); }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
