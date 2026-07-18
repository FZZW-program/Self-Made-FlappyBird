using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class scoremanager : MonoBehaviour
{
    public GameObject gamedifficultymanager;

    private audiomanager audiomanager;
    [SerializeField] private GameObject sunLight;
    [SerializeField] private GameObject grobalLight;

    private float nextTrageScore;
    public int m_score;
    private float difficultScoreAddDate;
    private void Start()
    {
        m_score = 0;
        nextTrageScore = 10;

        if (audiomanager.instance != null)
        {
            if (audiomanager.instance.isShader)
            {
                sunLight.SetActive(true);
                grobalLight.GetComponent<Light2D>().intensity = 1;
            }
            else
            {
                sunLight.SetActive(false);
                grobalLight.GetComponent<Light2D>().intensity = 0.8f;
            }
        }
    }

    public void Update()
    {
        Debug.Log("next Score" + nextTrageScore);
        if (nextTrageScore < m_score)
        {
            nextTrageScore += gamedifficultymanager.GetComponent<gamedifficultymanager>().difficultScoreAddDate;
            gamedifficultymanager.GetComponent<gamedifficultymanager>().DifficultAdd();
        }
    }
    public void SaveScoreDate()
    {
        playerprefsmanager.AllScore = playerprefsmanager.AllScore > m_score ? playerprefsmanager.AllScore : m_score;
        PlayerPrefs.Save();
    }

    public void UpdateScoreDate()
    {
        m_score++;
    }
}
