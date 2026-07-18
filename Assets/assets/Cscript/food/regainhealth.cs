using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class regainhealth : MonoBehaviour
{
    public Collider2D coll;
    public void Start()
    {
        coll = GetComponent<Collider2D>();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("bird"))
        {
            Debug.Log("小鸟吃到食物了");
            this.gameObject.SetActive(false);
            other.gameObject.GetComponent<birdstate>().BirdRegainHealth();
        }

    }
}
