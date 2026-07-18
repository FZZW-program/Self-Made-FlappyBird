using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class foodmanager : MonoBehaviour
{
    [Header("获取食物组件")]
    public GameObject[] food;
    public float foodCreateTime = 0f;
    //public float foodUpdateTime = 0f;

    [Header("食物生成位置")]
    public float x1 = 0f;
    public float x2 = 0f;

    public float y1 = 0f;
    public float y2 = 0f;

    [Header("食物存在时间")]
    public float foodExistTime = 0f;

    [Header("食物移动速度")]
    public float foodMoveSpeed = 0f;

    public void Start()
    {
        StartCoroutine(FoodCreate());
    }

    public IEnumerator FoodCreate()
    {
        while (true)
        {
            Debug.Log("食物已经创建");
            int foodState = Random.Range(0, food.Length);
            GameObject cloneFood = Instantiate(food[foodState], new Vector2(Random.Range(x1, x2), Random.Range(y1, y2)), food[foodState].transform.rotation);
            cloneFood.SetActive(true);
            Destroy(cloneFood, foodExistTime);

            yield return new WaitForSeconds(foodCreateTime);
        }
    }

    public void difficultAdd()
    {
        if (foodCreateTime < 6) foodCreateTime += 0.5f;
        if (foodMoveSpeed < 2) foodMoveSpeed -= 0.1f;
    }
}