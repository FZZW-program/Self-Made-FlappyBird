using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class birdhitted : MonoBehaviour
{

    [Header("bird被击退时间")]
    public float birdHittedAllTime = 0f;
    private float birdHittedNowTime = 0f;
    private bool isHitted = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        birdRebackFly();
    }

    //bird受击的一系列行为
    public void Hitted()
    {
        this.GetComponent<animation>().HitterAnimator();
        this.GetComponent<Rigidbody2D>().velocity = new Vector3(this.GetComponent<birdstate>().hitForce * -1, this.GetComponent<birdstate>().hitForce * -0.5f);
        isHitted = true;
        this.GetComponent<birdjump>().BirdIsHitted();
        birdHittedNowTime = birdHittedAllTime;
    }

    //bird被击退计时器
    private bool StaminaTimer()
    {
        if (birdHittedNowTime >= 0f)
        {
            birdHittedNowTime -= Time.deltaTime;
            return false;
        }
        else return true;

    }

    //bird恢复飞行
    public void birdRebackFly()
    {
        if (StaminaTimer()&&isHitted)
        {
            isHitted = false;
            this.GetComponent<birdjump>().BirdIsHitted();
            this.GetComponent<Rigidbody2D>().velocity = new Vector3(0f, this.GetComponent<Rigidbody2D>().velocity.y);
        }
    }
}
