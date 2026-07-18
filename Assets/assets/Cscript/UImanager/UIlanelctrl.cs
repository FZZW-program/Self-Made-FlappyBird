using Microsoft.Win32.SafeHandles;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIlanelctrl : MonoBehaviour
{
    public Image panelGo;
    public bool birdIsDead;
    private Vector2 zero = new Vector2(0f, 0f);

    public void Start()
    {
        birdIsDead = false;
    }
    void FixedUpdate()
    {
        if(birdIsDead)movePanel();
    }

    public void birdDead()
    {
        birdIsDead = true;
    }

    public void movePanel()
    {
        panelGo.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(panelGo.GetComponent<RectTransform>().anchoredPosition, zero, Time.deltaTime);
        //panelGo.rectTransform.localPosition = Vector2.Lerp(panelGo.transform.position, zero, Time.deltaTime);
        //panelGo.transform.position = Vector2.Lerp(panelGo.transform.position, zero, Time.deltaTime);
    }
}
