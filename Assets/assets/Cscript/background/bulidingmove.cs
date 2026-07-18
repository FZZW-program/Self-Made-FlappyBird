using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulidingmove : MonoBehaviour
{
    private float bulidMoveSpeed = 0f;
    public GameObject go;
    public void Start()
    {
        //go = GetComponent<GameObject>();
        bulidMoveSpeed = go.GetComponent<createbuliding>().bulidMoveSpeed;
    }
    void FixedUpdate()
    {
        this.GetComponent<Rigidbody2D>().velocity = new Vector2(bulidMoveSpeed, 0f);
        //this.transform.position += new Vector3(bulidMoveSpeed * Time.fixedDeltaTime, 0f, 0f);
    }
}
