using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipelinemanage : MonoBehaviour
{
    [Header("所有管道的移动速度")]
    public float allPipelineSpeed = 0f;
    public float createIntervalTime = 0f;
    public float updateIntervalTime = 0f;

    [Header("销毁管道所需时间")]
    public float destoryTime = 0f;
    [Header("获取管道的Obj")]
    public GameObject go;

    [Header("管道碎片存在时间和xy方向上物品散落的力")]
    public float fragmentDestoryTime = 0f;
    public float forceX = 0f;
    public float forceY = 0f;

    [Header("控制管道生成的位置")]
    public float CreateX = 0f;
    public float CreateYMax = 0f;
    public float CreateYMin = 0f;

    void Start()
    {
        updateIntervalTime = createIntervalTime;
        go.SetActive(false);
    }

    void Update()
    {

    }
    public void FixedUpdate()
    {
        if (PipelineTimer())DestoryPipeline(CreatePipeline());
    }
    public float GetMove() { return allPipelineSpeed; }

    //计时器，每间隔一定时间后输出true
    private bool PipelineTimer()
    {
        updateIntervalTime -= Time.deltaTime;
        if (updateIntervalTime >= 0f) return false;
        else
        {
            updateIntervalTime = createIntervalTime;
            return true;
        }
            
    }

    //随机生成管道
    private GameObject CreatePipeline()
    {
        GameObject onepip = Instantiate(go, new Vector3(CreateX, Random.Range(CreateYMin, CreateYMax), this.transform.position.z), go.transform.rotation);
        CloudManage(onepip);
        onepip.SetActive(true);
        return onepip;
    }

    //删除管道
    private void DestoryPipeline(GameObject onepip)
    {
        Destroy(onepip, destoryTime);
    }

    //管理云朵类型
    public void CloudManage(GameObject onepipe)
    {
        var cloudmath = Random.Range(0f, 4f);
        if (cloudmath >= 0f && cloudmath < 1f) onepipe.GetComponent<pipelinestatue>().goC1.SetActive(true);
        if (cloudmath >= 1f && cloudmath < 2f) onepipe.GetComponent<pipelinestatue>().goC2.SetActive(true);
        if (cloudmath >= 2f && cloudmath < 3f) onepipe.GetComponent<pipelinestatue>().goC3.SetActive(true);
        if (cloudmath >= 3f && cloudmath < 4f) onepipe.GetComponent<pipelinestatue>().goC4.SetActive(true);
    }

    public void difficultAdd()
    {
        if (CreateYMax < 1.7) CreateYMax += 0.1f;
        if (CreateYMin > -4) CreateYMin -= 0.1f;
        if (createIntervalTime > 1.4f)createIntervalTime -= 0.1f;
        if (allPipelineSpeed <= 2) allPipelineSpeed -= 0.1f;

    }
}
