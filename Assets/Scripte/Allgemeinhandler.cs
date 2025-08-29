using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Allgemeinhandler : MonoBehaviour
{
    public GameObject[] Frage;
    int zähler = 0;
    bool frageNullwar = false;

    public Animator Animator;
    public Animator FinalScore;
    public Animator startButton;

    public Level_handler lH;
    public Logo_rotator lR;

    public AudioClip Woosh;
    public AudioClip StartSound;
    public AudioClip FinalSound;
    public AudioSource AudioSource;

    private bool logoIstDa;
    private bool gameStarted;
    public bool canCallNextQuestion;

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (!logoIstDa)
            {
                logoIstDa = true;
                lR.LogoHolen();
                AudioSource.clip = Woosh; //choose the right clip that should play now
                AudioSource.Play();//play the sound
                return;
            }
            logoIstDa = false;
            lR.LogoWegmachen();
            AudioSource.clip = Woosh; //choose the right clip that should play now
            AudioSource.Play();//play the sound
            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) && gameStarted && canCallNextQuestion)
        {
            canCallNextQuestion = false;
            nächsteFrage();
            AudioSource.clip = Woosh; //choose the right clip that should play now
            AudioSource.Play();//play the sound
        }
    }

    public void startGame()
    {
        startButton.SetTrigger("startGame");
        gameStarted = true;
        Invoke("ScoreZeigen", 8.6f);
        lR.LogoWegmachen();
        AudioSource.clip = StartSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }

    public void weiter(bool richtiggewählt)
    {
        Invoke("ScoreZeigen", 1f);

        if (richtiggewählt == true)
        {
            lH.LevelUp();
            
        }
        else
        {
            lH.LevelDown();
        
        }
    }

    public void ScoreZeigen()
    {
        canCallNextQuestion = true;
        AudioSource.clip = Woosh; //choose the right clip that should play now
        AudioSource.Play();//play the sound
        Animator.SetBool("Zeigen",true);
    }

    public void ScoreWeg()
    {
        nächsteFrage();
        AudioSource.clip = Woosh; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }

    public void nächsteFrage()
    {
        Animator.SetBool("Zeigen", false);

        if (!frageNullwar) 
        {
            frageNullwar = true;
            Frage[0].SetActive(true);
        }      
        else if (frageNullwar == true) 
        {
            zähler = zähler + 1;

            if (zähler < Frage.Length)
            {
                Frage[zähler].SetActive(true);
            }
            else
            {
               lR.LogoHolen();
                AudioSource.clip = Woosh; //choose the right clip that should play now
                AudioSource.Play();//play the sound
                Invoke("FilaneZeigen", 1.5f);
            }
        }
        
        
    }

    public void FilaneZeigen()
    {
        FinalScore.SetBool("FInalAusklappen", true);
        AudioSource.clip = FinalSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
}
