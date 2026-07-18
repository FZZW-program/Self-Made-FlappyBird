using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UITimer : MonoBehaviour
{
    private float m_Time = 0f;
    public GameObject UIGo;

    void Start()
    {
        m_Time = UIGo.GetComponent<UImanager>().Timer;
        StartCoroutine(TimeDecline());
    }

    IEnumerator TimeDecline()
    {
        Time.timeScale = 0;
        while (true)
        {

            int a = (int)m_Time;
            if (a != 0) this.GetComponent<TextMeshProUGUI>().text = a.ToString();
            else this.GetComponent<TextMeshProUGUI>().text = "Go!";
            if (a == -1)
            {
                Time.timeScale = 1;
                enabled = false;
                this.gameObject.SetActive(false);
                yield break;
            }
            m_Time--;
            yield return new WaitForSecondsRealtime(1f);
        }
    }

}
