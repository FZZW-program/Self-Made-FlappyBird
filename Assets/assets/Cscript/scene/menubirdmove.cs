using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class menubirdmove : MonoBehaviour
{
    
    private menumanager menumanager;
    private float menuBirdMovePos;
    private float menuBirdMoveSpeed;
    void Start()
    {
        menuBirdMovePos = menumanager.instance.menuBirdMovePos;
        menuBirdMoveSpeed = menumanager.instance.menuBirdMoveSpeed;
    }

    void FixedUpdate()
    {
        menuBirdMovePos = menumanager.instance.menuBirdMovePos;
        menuBirdMoveSpeed = menumanager.instance.menuBirdMoveSpeed;
        MenuBirdMove();
    }

    //封面小鸟平滑移动
    private void MenuBirdMove()
    {
        float posY = Mathf.PingPong(Time.time * menuBirdMoveSpeed, menuBirdMovePos);
        gameObject.transform.position = new Vector3(this.transform.position.x, posY);
    }
}
