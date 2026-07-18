using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class menupanelscoreupdate : MonoBehaviour
{
    public int maxScore;
    void Start()
    {
        Debug.Log("AllScore = " + playerprefsmanager.AllScore);
        maxScore = 0;
        UpdateMaxScore();
    }

    public void UpdateMaxScore()
    {
        maxScore = playerprefsmanager.AllScore;
        /*if (playerprefsmanager.AllScore == null)
        {
            maxScore = 0;
        }
        else maxScore = playerprefsmanager.AllScore;*/
        this.GetComponent<TextMeshProUGUI>().text = maxScore.ToString();
    }
}
