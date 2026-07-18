using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIScore : MonoBehaviour
{
    public GameObject go;
    void Start()
    {
        
    }
    void Update()
    {
        this.GetComponent<TextMeshProUGUI>().text = go.GetComponent<scoremanager>().m_score.ToString();
    }
}
