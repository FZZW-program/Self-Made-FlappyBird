using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Experimental.RestService;
using UnityEngine;

public class playerprefsmanager : MonoBehaviour
{
    private const string KEY_SCORE_ALLGAME = "AllGame";
    private const string KEY_SCORE_MAXGAME = "MaxGame";

    private const string KEY_VOLUME_EFFECT = "Effect";
    private const string KEY_VOLUME_MUSIC = "Muic";

    private const string KEY_TOGGLE_LIGHT = "Light";
    public static int AllScore
    {
        get => PlayerPrefs.GetInt(KEY_SCORE_ALLGAME, 0);
        set
        {
            PlayerPrefs.SetInt (KEY_SCORE_ALLGAME, value);
        }
    }

    public static int MaxScore
    {
        get => PlayerPrefs.GetInt(KEY_SCORE_MAXGAME, 0);
        set
        {
            PlayerPrefs.SetInt(KEY_SCORE_MAXGAME, value);
        }
    }

    public static float VolumeEffect
    {
        get => PlayerPrefs.GetFloat(KEY_VOLUME_EFFECT, 1f);
        set
        {
            PlayerPrefs.SetFloat(KEY_VOLUME_EFFECT, value);
        }
    }

    public static float VolumeMusic
    {
        get => PlayerPrefs.GetFloat(KEY_VOLUME_MUSIC, 1f);
        set
        {
            PlayerPrefs.SetFloat(KEY_VOLUME_MUSIC, value);
        }
    }

    public static int ToggleLight
    {
        get => PlayerPrefs.GetInt(KEY_TOGGLE_LIGHT, 1);
        set
        {
            PlayerPrefs.SetInt(KEY_TOGGLE_LIGHT, value == 1 ? 1 : 0);
        }
    }
    
}
