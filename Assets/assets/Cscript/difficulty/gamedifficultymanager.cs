using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gamedifficultymanager : MonoBehaviour
{

    private pipelinemanage pipelinemanage;
    private foodmanager foodmanager;

    public float difficultAddDate;
    public float difficultScoreAddDate;

    public void Start()
    {
        pipelinemanage = this.GetComponent<pipelinemanage>();
        foodmanager = this.GetComponent<foodmanager>();
    }

    public void DifficultAdd()
    {
        pipelinemanage.difficultAdd();
        foodmanager.difficultAdd();
    }
}
