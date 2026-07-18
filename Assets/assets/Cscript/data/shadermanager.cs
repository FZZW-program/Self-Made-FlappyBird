using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class shadermanager : MonoBehaviour
{
    private audiomanager audiomanager;
    private int isSader;
    public GameObject toggleLight;

    public void Start()
    {
        isSader = playerprefsmanager.ToggleLight;
        audiomanager.instance.isShader = (isSader == 1) ? true : false;
        if(isSader == 1)toggleLight.SetActive(true);
        else toggleLight.SetActive(false);
    }

    public void ClickToggleLight()
    {
        if (isSader == 1)
        {
            isSader = 0;
            playerprefsmanager.ToggleLight = 0;
            audiomanager.instance.isShader = false;
            toggleLight.SetActive(false);
        }
        else
        {
            isSader = 1;
            playerprefsmanager.ToggleLight = 1;
            audiomanager.instance.isShader = true;
            toggleLight.SetActive(true);
        }
    }
}
