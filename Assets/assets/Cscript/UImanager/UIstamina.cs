using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIstamina : MonoBehaviour
{
    public Image stamina;
    public RectTransform staminaGO;
    private Vector3 beginPosition;
    void Start()
    {
        beginPosition = staminaGO.anchoredPosition;
    }
    void FixedUpdate()
    {
        
    }
    //对外提供接口，实时更新体力条填充情况
    public void StaminaUpdate(float proportion)
    {
        stamina.fillAmount = proportion;
    }

    //对外提供体力条震动接口
    public void StaminaVibration(bool bo)
    {
        if(bo) staminaGO.anchoredPosition = new Vector3(beginPosition.x + Random.Range(-5f, 5f), beginPosition.y + Random.Range(-5f, 5f), beginPosition.z);
        else staminaGO.anchoredPosition = beginPosition;
    }
}
