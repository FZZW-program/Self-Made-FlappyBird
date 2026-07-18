using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Events;

public class birdstate : MonoBehaviour
{
    private audiomanager audiomanager;
    [SerializeField] private AudioClip hitbgm;
    public GameObject birdUI;
    [Header("bird状态")]
    private int birdBlood = 3;
    //private UIblood.blood color = UIblood.blood.green;
    public float birdStamina = 0f;
    public float birdMaxStamina = 0f;
    public bool birdIsHaveStamina = true;

    [Header("bird恢复体力的状态")]
    public float beginBirdStaminaRestoreTime = 0f;
    public float updateBirdStaminaRestoreTime = 0f;

    [Header("bird受伤被击退距离")]
    public float hitForce = 0f;

    [Header("bir边界死亡的范围")]
    public float xRight = 0f;
    public float yDown = 0f;
    public float xLeft = 0f;
    public float yUp = 0f;

    public UnityEvent birdDead;
    void Start()
    {
        updateBirdStaminaRestoreTime = beginBirdStaminaRestoreTime;
        birdStamina = birdMaxStamina;
    }

    void FixedUpdate()
    {
        StaminaDecline();
        StaminaRestore();
        //使用UImanage接口传输体力条的状态
        birdUI.GetComponent<UImanager>().StaminaUpdate(birdMaxStamina, birdStamina);
        //实时检测bird是否死亡
        if(birdBlood == 0)BirdDead();
        //实时检测鸟是否超过边界
        BirdCrossTheLine();
    }

    //bird死亡
    public void BirdDead()
    {
        Destroy(this.gameObject, 5f);
        birdUI.GetComponent<UIlanelctrl>().birdIsDead = true;
        this.GetComponent<animation>().DeadAnimator();
        this.GetComponent<birdhitted>().enabled = false;
        this.GetComponent<birdjump>().enabled = false;
        this.GetComponent<Collider2D>().enabled = false;
        birdDead.Invoke();
        enabled = false;
    }

    //bird受到碰撞
    public void BirdHitted()
    {
        /*switch (birdBlood)
        {
            case 1:
                color = UIblood.blood.red;
                break;
            case 2:
                color = UIblood.blood.yellow;
                break;
            case 3:
                color = UIblood.blood.green;
                break;
        }*/
        if (birdBlood > 0)birdBlood -= 1;
        this.GetComponent<birdhitted>().Hitted();
        birdUI.GetComponent<UImanager>().SwitchBlood(/*color*/);
    }

    //bird碰到水果回血
    public void BirdRegainHealth()
    {
        if (birdBlood != 3)
        {
            /*switch (birdBlood)
            {
                case 1:
                    color = UIblood.blood.red;
                    break;
                case 2:
                    color = UIblood.blood.yellow;
                    break;
                case 3:
                    color = UIblood.blood.green;
                    break;
            }*/
            birdBlood += 1;
            birdUI.GetComponent<UImanager>().RegainHealth(/*color*/);
        }
    }

    //bird体力条的消耗
    public void StaminaDecline()
    {
        if(this.GetComponent<birdjump>().IsShift() && this.GetComponent<birdjump>().IsJump())birdStamina -= Time.deltaTime;
        if (birdStamina > 0) birdIsHaveStamina = true;
        else birdIsHaveStamina = false;
    }

    //bird体力条的恢复
    public void StaminaRestore()
    {
        if (this.GetComponent<birdjump>().IsShift()) updateBirdStaminaRestoreTime = beginBirdStaminaRestoreTime;
        if (StaminaTimer() && birdStamina < birdMaxStamina) birdStamina += Time.deltaTime;
        //避免超过最大体力限制
        if (birdStamina > birdMaxStamina) birdStamina = birdMaxStamina;
    }
    //bird体力恢复计时器
    private bool StaminaTimer()
    {
        if (updateBirdStaminaRestoreTime >= 0f)
        {
            updateBirdStaminaRestoreTime -= Time.deltaTime;
            return false;
        }
        else return true;

    }

    //bird碰到边界死亡
    private void BirdCrossTheLine()
    {
        if(transform.position.x < xLeft || transform.position.x > xRight || transform.position.y < yDown || transform.position.y > yUp)
        {
            birdUI.GetComponent<UImanager>().SwitchBlood(/*color*/);
            birdUI.GetComponent<UImanager>().SwitchBlood(/*color*/);
            birdUI.GetComponent<UImanager>().SwitchBlood(/*color*/);
            birdBlood = 0;
        }
    }

    public void HittedBGM()
    {
        if (audiomanager.instance != null) Debug.Log("单例模式正常");
        if (hitbgm != null) Debug.Log("bgm'正常");
        if (audiomanager.instance != null && hitbgm != null) audiomanager.instance.PlaysfxMusic(hitbgm);
    }
}