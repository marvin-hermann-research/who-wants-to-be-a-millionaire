using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations;

public class Joker : MonoBehaviour
{
    public Image JokerFifty;
    public Image JokerPublikum;
    public Image JokerTelefon;

    bool schonBenutzt = false;

    public Animator Animator;
    private bool ausgeklappt = false;
    public Fragen_handler fH;
    public Custom_frage_alles_richtig fC;

    public AudioClip JokerSound;
    public AudioSource AudioSource;
    public AudioClip Woosh;

    public bool canCallJoker;

    void Update()
    {
       //Joker auswählbar durch J K L oder draufklicken -> J = 50:50    K = Publikum    L = Telefon
       // Alle Joker kann man durch    R   reloaden
       // Joker Pannel durch Rechtemaustaste ausklappen
        
        fH = GameObject.FindObjectOfType<Fragen_handler>();
        fC = GameObject.FindObjectOfType<Custom_frage_alles_richtig>();

        if (Input.GetKeyDown(KeyCode.Mouse1) && ausgeklappt == false && canCallJoker)
        {
            Animator.SetBool("Ausklappen", true);
            ausgeklappt = true;
            AudioSource.clip = Woosh; //choose the right clip that should play now
            AudioSource.Play();//play the sound
        }
        else if (Input.GetKeyDown(KeyCode.Mouse1) && ausgeklappt == true)
        {
            Animator.SetBool("Ausklappen", false);
            ausgeklappt = false;
            AudioSource.clip = Woosh; //choose the right clip that should play now
            AudioSource.Play();//play the sound
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            JokerReload();
        }
    }

    public void AllesRichtigFuffi()
    {
        schonBenutzt = false;
        JokerFifty.color = new Color32(255, 255, 255, 255);
        Animator.SetBool("Wackeln", true);
        Invoke("WackelRücksetz", 1f);
    }
    public void WackelRücksetz()
    {
        Animator.SetBool("Wackeln", false);
    }
    public void JokerReload()
    {
        schonBenutzt = false;
        JokerFifty.color = new Color32(255, 255, 255, 255);
        JokerPublikum.color = new Color32(255, 255, 255, 255);
        JokerTelefon.color = new Color32(255, 255, 255, 255);
    }

    public void Fifty()
    {
        if (schonBenutzt == false)
        {
            JokerFifty.color = new Color32(255, 255, 255, 47);
            schonBenutzt = true;
            if (fC == null)
            {
                fH.FünfzigerJoker();
                AudioSource.clip = JokerSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
            else
            {
                fC.FünfzigerJoker();
                AudioSource.clip = JokerSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
            
        }
    }
    public void Publikum()
    {
        JokerPublikum.color = new Color32(255, 255, 255, 47);
        AudioSource.clip = JokerSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
    public void Telefon()
    {
        JokerTelefon.color = new Color32(255, 255, 255, 47);
        AudioSource.clip = JokerSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
}
