using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animation : MonoBehaviour
{
    public Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        if (this.GetComponent<birdjump>().IsJump()) anim.SetBool("isJump", true);
        else anim.SetBool("isJump", false);
        if (this.GetComponent<birdjump>().IsShift()) anim.SetBool("isShift", true);
        else anim.SetBool("isShift", false);
        if (this.GetComponent<birdjump>().IsGlide()) anim.SetBool("isGlide", true);
        else anim.SetBool("isGlide", false);

    }

    public void HitterAnimator()
    {
        anim.SetTrigger("isHitted");
    }

    public void GlideAnimator()
    {
        anim.SetTrigger("istGlide");
    }

    public void DeadAnimator()
    {
        anim.SetBool("isDead", true);
    }
}
