using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class foodmove : MonoBehaviour
{
    //获取管理脚本来获取速度
    public GameObject manageGo;
    private float moveSpeed;
    public void Start()
    {
        if(manageGo != null)
        {
            moveSpeed = manageGo.GetComponent<foodmanager>().foodMoveSpeed;
        }
    }

    public void FixedUpdate()
    {
        this.transform.position += new Vector3(moveSpeed * Time.fixedDeltaTime, 0f, 0f);
    }

}
