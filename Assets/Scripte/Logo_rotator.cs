using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Logo_rotator : MonoBehaviour
{
    public GameObject Rand;
    public GameObject filling;

    public Animator Animator;

    private void Start()
    {
        InvokeRepeating("Drehen", 2f, 7f);
        InvokeRepeating("Drehen2", 2f, 16f);
    }
    
    public void LogoWegmachen()
    {
        Animator.SetTrigger("LogoBewegen");
    }

    public void LogoHolen()
    {
        Animator.SetTrigger("LogoBewegen");
    }

    public void Drehen2()
    {
        Animator.SetBool("DrehenD", true);
        Invoke("Rücksetzen2", 1f);
    }
    public void Rücksetzen2()
    {
        Animator.SetBool("DrehenD", false);
    }

    public void Drehen()
    {
        Animator.SetBool("Drehen",true);
        Invoke("Rücksetzen", 1f);
    }
    public void Rücksetzen()
    {
        Animator.SetBool("Drehen", false);
    }
}
