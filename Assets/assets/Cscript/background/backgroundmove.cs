using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class backgroundmove : MonoBehaviour
{
    public GameObject manageGo;
    private float moveSpeed;
    private float beginX;
    private float endX;
    // Start is called before the first frame update
    void Start()
    {
        beginX = manageGo.GetComponent<backgroundmanager>().beginXPosition;
        endX = manageGo.GetComponent<backgroundmanager>().endXPosition;
        /*if (CompareTag("farfarbackground"))moveSpeed = manageGo.GetComponent<backgroundmanager>().moveFarFarBackground;
        if (CompareTag("road")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveRoad;
        if (CompareTag("river")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveRiver;
        if (CompareTag("guardrail")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveGuardrail;
        if (CompareTag("sky")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveSky;*/
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (CompareTag("farfarbackground")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveFarFarBackground;
        if (CompareTag("road")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveRoad;
        if (CompareTag("river")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveRiver;
        if (CompareTag("guardrail")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveGuardrail;
        if (CompareTag("sky")) moveSpeed = manageGo.GetComponent<backgroundmanager>().moveSky;
        this.GetComponent<Rigidbody2D>().velocity = new Vector2(moveSpeed * -1, this.GetComponent<Rigidbody2D>().velocity.y);
        if(this.transform.position.x <= endX)this.transform.position = new Vector2(beginX, this.transform.position.y);
    }
}
