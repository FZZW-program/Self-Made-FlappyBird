using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class closesettingpanel : MonoBehaviour
{
    public GameObject settingPanel;
    public void CloseSettingPanel()
    {
        settingPanel.SetActive(false);
    }
}
