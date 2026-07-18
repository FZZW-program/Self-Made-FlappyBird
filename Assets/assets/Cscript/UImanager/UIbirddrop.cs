using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIbirddrop : MonoBehaviour
{
    public SpriteRenderer sr;
    public Image i;
    public void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        i = GetComponent<Image>();
    }
    void FixedUpdate()
    {
        i.sprite = sr.sprite;
    }
}
