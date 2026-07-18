using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class scenectrl : MonoBehaviour
{
    private audiomanager audiomanager;
    public GameObject settingPanel;
    [SerializeField] private AudioClip bgm;
    [SerializeField] private GameObject panelSetting;
    [SerializeField] private UnityEvent loadVolume;
    public void Start()
    {
        loadVolume?.Invoke();
        audiomanager.instance.StopMusic();
        if(bgm != null||audiomanager.instance != null)
        { audiomanager.instance.PlayMusic(bgm); }
        //panelSetting.SetActive(false);

    }
    //载入游戏场景
    public void LoadGameScene()
    {
        SceneManager.LoadScene("Game");
    }

    //载入菜单场景
    public void LoadMenuScene()
    {
        SceneManager.LoadScene("Menu");
    }

    //重开场景
    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //打开设置面板
    public void OpenSettingPanel()
    {
        settingPanel.SetActive(true);
    }
}
