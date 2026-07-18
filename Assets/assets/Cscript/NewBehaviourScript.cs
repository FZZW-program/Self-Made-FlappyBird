using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public Collider2D c2;

    void Start()
    {
        c2 = GetComponent<Collider2D>();
        c2.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    //public void OnCollisionEnter2D(Collision2D collision)
    //{
    //    Debug.Log("碰撞成果");
    //}
    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("碰撞成果");
    }
}
