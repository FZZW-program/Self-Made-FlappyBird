using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class birdjump : MonoBehaviour
{
    public Rigidbody2D rb;
    public float jumpNorForce = 0f;
    public float jumpNowForce = 0f;
    public float jumpMaxForce = 0f;

    //bird是否被击退
    public bool isHitted = false;
    //存放bird上移的控制和加速上移的控制
    public UnityEvent birdJump;
    //存放bird滑行的控制
    public UnityEvent birdGlide;
    void Start()
    {
        isHitted = false;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (IsJump() && !isHitted) 
        {
            birdJump.Invoke();
        }

        if (IsGlide() && !isHitted)
        {
            birdGlide.Invoke();
        }
    }

    //bird死亡结果
    public void BirdDead()
    {
        enabled = false;
    }

    //检测玩家是否按下跳跃键
    public bool IsJump()
    {
        if (Input.GetKey("up"))return true;
        else return false;
    }

    //检测玩家是否按下滑行键
    public bool IsGlide()
    {
        if (Input.GetKey("down")) return true;
        else return false;
    }

    //检测玩家是否按下蓄力键
    public bool IsShift()
    {
        if(Input.GetKey(KeyCode.LeftShift) && this.GetComponent<birdstate>().birdIsHaveStamina)return true;
        else return false;
    }

    //bird是否加速上升
    public void BirdShiftJump()
    {
        if (IsShift()) jumpNowForce = jumpMaxForce;
        else jumpNowForce = jumpNorForce;
    }

    //bird滑行
    public void BirdGlide()
    {
        rb.velocity = new Vector2(0f, 0f);
    }

    //bird跳跃
    public void BirdJump()
    {
        rb.velocity = new Vector3(rb.velocity.x, jumpNowForce, 0f);
    }

    //bird是否被硬控
    public void BirdIsHitted()
    {
        isHitted = !isHitted;
    }
}
