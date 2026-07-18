using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class createbuliding : MonoBehaviour
{
    [Header("建筑物销毁的时间")]
    public float left = 0f;
    public float right = 0f;

    [Header("建筑生成位置")]
    public float x = 0f;
    public float y = 0f;
    public float z = 0f;

    [Header("建筑之间的生成间隔")]
    public float createTime = 0f;
    public GameObject[] bulidingbg;

    [Header("建筑移动速度")]
    public float bulidMoveSpeed = 0f;
    public void createBulid(GameObject go)
    {
        float existTime = Random.Range(left, right);
        GameObject cloneGo = Instantiate(go, new Vector3(x, go.transform.position.y, z), go.transform.rotation);
        cloneGo.SetActive(true);
        Destroy(cloneGo, existTime * 1.3f);
        //yield return new WaitForSeconds(existTime);
    }

    public IEnumerator electBulid()
    {
        while (true)
        {
            int randomIndex = Random.Range(0, bulidingbg.Length);
            GameObject nowBulid = bulidingbg[randomIndex];
            //StartCoroutine(createBulid(nowBulid));
            createBulid(nowBulid);
            yield return new WaitForSeconds(Random.Range(createTime * 0.5f, createTime * 2f));
        }
    }

    public void Start()
    {
        StartCoroutine(electBulid());
    }
}
