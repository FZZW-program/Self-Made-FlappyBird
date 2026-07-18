using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipelinemove : MonoBehaviour
{
    private float moveSpeed;
    public GameObject go;
    void Start()
    {
        //go = GetComponent<GameObject>();
    }

    void Update()
    {
        ObjectMove();
    }

    private void FixedUpdate()
    {
        GetMove();
    }
    //挂在物体进行移动
    public void ObjectMove()
    {
        this.GetComponent<Rigidbody2D>().velocity = new Vector2(moveSpeed, this.GetComponent<Rigidbody2D>().velocity.y);
        //this.transform.position += new Vector3(moveSpeed, 0f, 0f);
    }
    //统一获取物体移动速度
    private void GetMove()
    {
        moveSpeed = go.GetComponent<pipelinemanage>().GetMove();
    }
}
