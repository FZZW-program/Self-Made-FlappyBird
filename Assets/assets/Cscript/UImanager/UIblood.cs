using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIblood : MonoBehaviour
{
    public Image redBlood;
    public Image yellowBlood;
    public Image greenBlood;

    private Image nowBlood;

    private bool isCloseBloodDecline = true;
    private bool isCloseBloodRegain = true;

    private int bloodDeclineTime = 0;
    private int bloodRegainTime = 0;


    //提供血条编号
    public enum blood
    {
        up, green, yellow, red,
    }

    private blood bloodstate;
    private void Start()
    {
        bloodstate = blood.up;

        nowBlood = greenBlood;
        isCloseBloodDecline = true;
        isCloseBloodRegain = true;
    }

    void FixedUpdate()
    {
        //Debug.Log("now 差值: " + (bloodRegainTime - bloodDeclineTime));
        //Debug.Log("now 状态: " + bloodstate);
        ComputeBlood();
        if (!isCloseBloodDecline)BloodDecline(nowBlood);
        if (!isCloseBloodRegain)BloodRegain(nowBlood);
    }

    //UI显示血量减少的函数
    private void BloodDecline(Image blood)
    {
        if (blood.fillAmount > 0)
        {
            blood.fillAmount -= 0.03f;
        }
        else
        {
            isCloseBloodDecline = true;
        }
    }

    //UI显示血量增加的函数
    private void BloodRegain(Image blood)
    {
        if (blood.fillAmount < 1)
        {
            blood.fillAmount += 0.03f;
        }
        else
        {
            isCloseBloodRegain = true;
            if (bloodstate == UIblood.blood.yellow)
            {
                nowBlood = greenBlood;
                bloodstate = UIblood.blood.green;
            }
            else if (bloodstate == UIblood.blood.red)
            {
                nowBlood = yellowBlood;
                bloodstate = UIblood.blood.yellow;
            }
            else if (bloodstate == UIblood.blood.green)
            {
                bloodRegainTime = 0;
                bloodstate = UIblood.blood.up;
            }
            else if (bloodstate == UIblood.blood.up)
            {

            }
        }
    }

    //对外提供接口，来减少对应的血条
    public void SwitchBlood(/*blood blood*/)
    {
        bloodDeclineTime++;
    }

    //对外提供接口，来增加对应的血条
    public void RegainHealth(/*blood blood*/)
    {
        bloodRegainTime++;
    }

    //血量的计算
    public void ComputeBlood()
    {
        if (isCloseBloodRegain && isCloseBloodDecline)
        {
            if (bloodRegainTime - bloodDeclineTime > 0)
            {
                bloodRegainTime -= (bloodDeclineTime + 1);
                bloodDeclineTime = 0;

                isCloseBloodRegain = false;

            }
            else if (bloodDeclineTime - bloodRegainTime > 0)
            {
                bloodDeclineTime -= (bloodRegainTime + 1);
                bloodRegainTime = 0;

                isCloseBloodDecline = false;
                if(bloodstate == UIblood.blood.up)
                {
                    nowBlood = greenBlood;
                    bloodstate = UIblood.blood.green;
                }
                else if (bloodstate == UIblood.blood.green)
                {
                    nowBlood = yellowBlood;
                    bloodstate = UIblood.blood.yellow;
                }
                else if (bloodstate == UIblood.blood.yellow)
                {
                    nowBlood = redBlood;
                    bloodstate = UIblood.blood.red;
                }
                else if (bloodstate == UIblood.blood.red)
                {
                    bloodDeclineTime = 0;
                }
            }
            else
            {
                bloodRegainTime = 0;
                bloodDeclineTime = 0;
            }

        }
    }
}
