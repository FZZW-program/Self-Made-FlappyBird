using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UImanager : MonoBehaviour
{
    private float last = 0f;
    [Header("游戏开始计时器")]
    public float Timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //管理层对外提供接口，实时控制UIstamina脚本更新体力条填充状态
    public void StaminaUpdate(float max, float now)
    {
        if (last != now)
        {
            GetComponent<UIstamina>().StaminaVibration(true);
            last = now;
            Debug.Log("体力条开始震动");
        }
        else GetComponent<UIstamina>().StaminaVibration(false);
        GetComponent<UIstamina>().StaminaUpdate(now / max);
    }

    //通过参数来控制血条的减少
    public void SwitchBlood(/*UIblood.blood color*/)
    {
        GetComponent<UIblood>().SwitchBlood(/*color*/);
    }

    //通过参数来控制血条的增加
    public void RegainHealth(/*UIblood.blood color*/)
    {
        GetComponent<UIblood>().RegainHealth(/*color*/);
    }
}
