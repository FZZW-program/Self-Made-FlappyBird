using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class pipelinegetscore : MonoBehaviour
{
    public UnityEvent GetScore;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("bird"))
        {
            GetScore?.Invoke();
        }

    }
}
