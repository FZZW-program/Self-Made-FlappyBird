using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipelinedestory : MonoBehaviour
{
    private Collider2D pipelineCollider;
    private float x, y;

    [Header("四个释放碎片的位置")]
    public GameObject pipePosition1;
    public GameObject pipePosition2;
    public GameObject pipePosition3;
    public GameObject pipePosition4;

    [Header("六个碎片的GO")]
    public GameObject pipeFragment1;
    public GameObject pipeFragment2;
    public GameObject pipeFragment3;
    public GameObject pipeFragment4;
    public GameObject pipeFragment5;
    public GameObject pipeFragment6;

    [Header("获取碎片消失时间")]
    public GameObject pipManage;

    void Start()
    {
        pipelineCollider = GetComponent<Collider2D>();
        pipelineCollider.isTrigger = true;
        x = pipManage.GetComponent<pipelinemanage>().forceX;
        y = pipManage.GetComponent<pipelinemanage>().forceY;
    }

    void Update()
    {
        //isDestoryPipeline();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("bird"))
        {
            Debug.Log("管道被碰撞摧毁");
            GameObject bird = other.gameObject;
            bird.GetComponent<birdstate>().BirdHitted();
            bird.GetComponent<birdstate>().HittedBGM();
            Debug.Log("小鸟击退");
            CloseSetActive();
            FragmentDrop();
        }

    }
    //关闭pipeline的setactive
    private void CloseSetActive()
    {
        gameObject.SetActive(false);
    }
    //随机生成管道碎片并向四周发射
    private void FragmentDrop()
    {
        Debug.Log(x + " x " + y + " y");
        GameObject g1 = Instantiate(pipeFragment1 , pipePosition1.transform.position, pipeFragment1.transform.rotation);
        g1.SetActive(true);
        g1.GetComponent<Rigidbody2D>().velocity = new Vector3(Random.Range(-x, y), Random.Range(-x, y), 0f);
        Destroy(g1, pipManage.GetComponent<pipelinemanage>().fragmentDestoryTime);

        GameObject g2 = Instantiate(pipeFragment2, pipePosition1.transform.position, pipeFragment1.transform.rotation);
        g2.SetActive(true);
        g2.GetComponent<Rigidbody2D>().velocity = new Vector3(Random.Range(-x, y), Random.Range(-x, y), 0f);
        Destroy(g2, pipManage.GetComponent<pipelinemanage>().fragmentDestoryTime);

        GameObject g3 = Instantiate(pipeFragment3, pipePosition3.transform.position, pipeFragment3.transform.rotation);
        g3.SetActive(true);
        g3.GetComponent<Rigidbody2D>().velocity = new Vector3(Random.Range(-x, y), Random.Range(-x, y), 0f);
        Destroy(g3, pipManage.GetComponent<pipelinemanage>().fragmentDestoryTime);

        GameObject g4 = Instantiate(pipeFragment4, pipePosition3.transform.position, pipeFragment3.transform.rotation);
        g4.SetActive(true);
        g4.GetComponent<Rigidbody2D>().velocity = new Vector3(Random.Range(-x, y), Random.Range(-x, y), 0f);
        Destroy(g4, pipManage.GetComponent<pipelinemanage>().fragmentDestoryTime);

        GameObject g5 = Instantiate(pipeFragment5, pipePosition2.transform.position, pipeFragment2.transform.rotation);
        g5.SetActive(true);
        g5.GetComponent<Rigidbody2D>().velocity = new Vector3(Random.Range(-x, y), Random.Range(-x, y), 0f);
        Destroy(g5, pipManage.GetComponent<pipelinemanage>().fragmentDestoryTime);

        GameObject g6 = Instantiate(pipeFragment6, pipePosition4.transform.position, pipeFragment4.transform.rotation);
        g6.SetActive(true);
        g6.GetComponent<Rigidbody2D>().velocity = new Vector3(Random.Range(-x, y), Random.Range(-x, y), 0f);
        Destroy(g6, pipManage.GetComponent<pipelinemanage>().fragmentDestoryTime);


    }
}
