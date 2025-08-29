using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;
using TMPro;


public class Fragen_handler : MonoBehaviour
{
    public GameObject AuswahlA;
    public GameObject AuswahlB;
    public GameObject AuswahlC;
    public GameObject AuswahlD;

    private bool Agewählt = false;
    private bool Bgewählt = false;
    private bool Cgewählt = false;
    private bool Dgewählt = false;

    public GameObject FalschA;
    public GameObject FalschB;
    public GameObject FalschC;
    public GameObject FalschD;

    public GameObject RichtigA;
    public GameObject RichtigB;
    public GameObject RichtigC;
    public GameObject RichtigD;

    public bool AistRichtig = false;
    public bool BistRichtig = false;
    public bool CistRichtig = false;
    public bool DistRichtig = false;

    public GameObject NeutralA;
    public GameObject NeutralB;
    public GameObject NeutralC;
    public GameObject NeutralD;

    public TMP_Text fragenText;

    public TMP_Text Atext;
    public TMP_Text Btext;
    public TMP_Text Ctext;
    public TMP_Text Dtext;
    
    public TMP_Text ADiamand;
    public TMP_Text BDiamand;
    public TMP_Text CDiamand;
    public TMP_Text DDiamand;

    public TMP_Text A;
    public TMP_Text B;
    public TMP_Text C;
    public TMP_Text D;

    public bool BildFrage = false;

    public Animator Animator;

    private Allgemeinhandler aH;

    public bool RichtigGewählt;

    public ParticleSystem Richtig1;
    public ParticleSystem Richtig2;

    public ParticleSystem Falsch1;
    public ParticleSystem Falsch2;

    public AudioClip RichtigSound;
    public AudioClip FalschSound;
    public AudioClip SelectSound;
    public AudioSource AudioSource;
    public AudioClip Woosh;

    private bool allesRichtig;

    private void Awake()
    {
        aH = GameObject.FindObjectOfType<Allgemeinhandler>();
        
        //alle fragen daten aus dem Loader laden
        int fragenNummer = System.Array.IndexOf(aH.Frage, this.gameObject) + 1;
        var (frage, antwortA, antwortB, antwortC, antwortD, ARichtig, BRichtig, CRichtig, DRichtig) = FindObjectOfType<Loader>().createQuestion(fragenNummer);

        fragenText.text = frage;


        Atext.text = antwortA;
        Btext.text = antwortB;
        Ctext.text = antwortC;
        Dtext.text = antwortD;

        AistRichtig = ARichtig;
        BistRichtig = BRichtig;
        CistRichtig = CRichtig;
        DistRichtig = DRichtig;

        if (ARichtig && BRichtig && CRichtig && DRichtig)
        {
            allesRichtig = true;
        }
    }

    private void Start()
    {
        Redo();
        Invoke("SlideHoch", 1f);  
    }

    void Update()
    {
       // Auswahlmöglichkeiten sind wählbar durch tasten 1 bis 4 oder durch mit maus draufklicken
       // Auflösen geht nur wenn etwas ausgewählt wurde, durch Enter drücken oder mitz Maus auf Frage drücken
       //Durch Drücken von der Enter Taste kann man das Auswählen UND Auflösen Rückgängig machen (Frage neu Laden)
       //Pfeiltaste Rechts für nächste slide  MAN KANN NUR VORWÄRTS
        
        if (Input.GetKeyDown("1"))
        {
            A_gewählt();
        }
        if (Input.GetKeyDown("2"))
        {
            B_gewählt();
        }
        if (Input.GetKeyDown("3"))
        {
            C_gewählt();
        }
        if (Input.GetKeyDown("4"))
        {
            D_gewählt();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Redo();
        }
    }

    public void SlideHoch()
    {
        FindObjectOfType<Joker>().canCallJoker = true;
        Animator.SetBool("Hochkommen", true);
        AudioSource.clip = Woosh; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }

    public void SlideWechsel()
    {
        AudioSource.clip = Woosh;
        AudioSource.Play();
        FindObjectOfType<Joker>().canCallJoker = false;
        Animator.SetBool("Hochkommen", false);
        if (!BildFrage)
        {
            aH.weiter(RichtigGewählt);
            Animator.SetBool("bildHolen", false);
            Invoke("Deaktivieren", 1.3f);
        }
        else if (BildFrage == true)
        {
            Animator.SetBool("bildHolen", true);
            Invoke("SlideWechsel",5f);
            BildFrage = false;
        }
        
        
    }

    public void Deaktivieren()
    {
        this.gameObject.SetActive(false);
    }
    public void FünfzigerJoker()
    {
        if (allesRichtig)
        {
            Joker jk = GameObject.FindObjectOfType<Joker>();//Shake den 50/50 knopf
            jk.AllesRichtigFuffi();
            return;
        }

        AuswahlA.SetActive(false);
        AuswahlB.SetActive(false);
        AuswahlC.SetActive(false);
        AuswahlD.SetActive(false);

        if (AistRichtig)
        {
            int randomZahl = Random.Range(1, 4);

            if (randomZahl == 1)
            {
                NeutralB.GetComponent<Image>().color = new Color32(255,255,255, 25);
                NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Btext.color = new Color32(255, 255, 255, 25);
                Ctext.color = new Color32(255, 255, 255, 25);
                BDiamand.color = new Color32(255, 255, 255, 25);
                CDiamand.color = new Color32(255, 255, 255, 25);
                B.color = new Color32(255, 255, 255, 25);
                C.color = new Color32(255, 255, 255, 25);
            }
            else if (randomZahl == 2)
            {
                NeutralB.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Btext.color = new Color32(255, 255, 255, 25);
                Dtext.color = new Color32(255, 255, 255, 25);
                BDiamand.color = new Color32(255, 255, 255, 25);
                DDiamand.color = new Color32(255, 255, 255, 25);
                B.color = new Color32(255, 255, 255, 25);
                D.color = new Color32(255, 255, 255, 25);
            }
            else
            {
                NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Dtext.color = new Color32(255, 255, 255, 25);
                Ctext.color = new Color32(255, 255, 255, 25);
                DDiamand.color = new Color32(255, 255, 255, 25);
                CDiamand.color = new Color32(255, 255, 255, 25);
                D.color = new Color32(255, 255, 255, 25);
                C.color = new Color32(255, 255, 255, 25);
            }
        }
        else if (BistRichtig)
        {
            int randomZahl = Random.Range(1, 4);

            if (randomZahl == 1)
            {
                NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Atext.color = new Color32(255, 255, 255, 25);
                Ctext.color = new Color32(255, 255, 255, 25);
                ADiamand.color = new Color32(255, 255, 255, 25);
                CDiamand.color = new Color32(255, 255, 255, 25);
                A.color = new Color32(255, 255, 255, 25);
                C.color = new Color32(255, 255, 255, 25);
            }
            else if (randomZahl == 2)
            {
                NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Atext.color = new Color32(255, 255, 255, 25);
                Dtext.color = new Color32(255, 255, 255, 25);
                ADiamand.color = new Color32(255, 255, 255, 25);
                DDiamand.color = new Color32(255, 255, 255, 25);
                A.color = new Color32(255, 255, 255, 25);
                D.color = new Color32(255, 255, 255, 25);
            }
            else
            {
                NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Dtext.color = new Color32(255, 255, 255, 25);
                Ctext.color = new Color32(255, 255, 255, 25);
                DDiamand.color = new Color32(255, 255, 255, 25);
                CDiamand.color = new Color32(255, 255, 255, 25);
                D.color = new Color32(255, 255, 255, 25);
                C.color = new Color32(255, 255, 255, 25);
            }
        }
        else if (CistRichtig)
        {
            int randomZahl = Random.Range(1, 4);

            if (randomZahl == 1)
            {
                NeutralB.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Btext.color = new Color32(255, 255, 255, 25);
                Atext.color = new Color32(255, 255, 255, 25);
                BDiamand.color = new Color32(255, 255, 255, 25);
                ADiamand.color = new Color32(255, 255, 255, 25);
                B.color = new Color32(255, 255, 255, 25);
                A.color = new Color32(255, 255, 255, 25);
            }
            else if (randomZahl == 2)
            {
                NeutralB.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Dtext.color = new Color32(255, 255, 255, 25);
                Btext.color = new Color32(255, 255, 255, 25);
                BDiamand.color = new Color32(255, 255, 255, 25);
                DDiamand.color = new Color32(255, 255, 255, 25);
                B.color = new Color32(255, 255, 255, 25);
                D.color = new Color32(255, 255, 255, 25);
            }
            else
            {
                NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Dtext.color = new Color32(255, 255, 255, 25);
                Atext.color = new Color32(255, 255, 255, 25);
                DDiamand.color = new Color32(255, 255, 255, 25);
                ADiamand.color = new Color32(255, 255, 255, 25);
                D.color = new Color32(255, 255, 255, 25);
                A.color = new Color32(255, 255, 255, 25);
            }
        }
        else if (DistRichtig)
        {
            int randomZahl = Random.Range(1, 4);

            if (randomZahl == 1)
            {
                NeutralB.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Btext.color = new Color32(255, 255, 255, 25);
                Atext.color = new Color32(255, 255, 255, 25);
                BDiamand.color = new Color32(255, 255, 255, 25);
                ADiamand.color = new Color32(255, 255, 255, 25);
                B.color = new Color32(255, 255, 255, 25);
                A.color = new Color32(255, 255, 255, 25);
            }
            else if (randomZahl == 2)
            {
                NeutralB.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Btext.color = new Color32(255, 255, 255, 25);
                Ctext.color = new Color32(255, 255, 255, 25);
                BDiamand.color = new Color32(255, 255, 255, 25);
                CDiamand.color = new Color32(255, 255, 255, 25);
                B.color = new Color32(255, 255, 255, 25);
                C.color = new Color32(255, 255, 255, 25);
            }
            else
            {
                NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 25);
                Atext.color = new Color32(255, 255, 255, 25);
                Ctext.color = new Color32(255, 255, 255, 25);
                ADiamand.color = new Color32(255, 255, 255, 25);
                CDiamand.color = new Color32(255, 255, 255, 25);
                A.color = new Color32(255, 255, 255, 25);
                C.color = new Color32(255, 255, 255, 25);
            }
        }
    }

    public void Redo()
    {
        RichtigA.SetActive(false);
        RichtigB.SetActive(false);
        RichtigC.SetActive(false);
        RichtigD.SetActive(false);

        AuswahlA.SetActive(false);
        AuswahlB.SetActive(false);
        AuswahlC.SetActive(false);
        AuswahlD.SetActive(false);

        FalschA.SetActive(false);
        FalschB.SetActive(false);
        FalschC.SetActive(false);
        FalschD.SetActive(false);

        NeutralA.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        NeutralB.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        NeutralC.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        NeutralD.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
        
        Atext.color = new Color32(255, 255, 255, 255);
        Btext.color = new Color32(255, 255, 255, 255);
        Dtext.color = new Color32(255, 255, 255, 255);
        Ctext.color = new Color32(255, 255, 255, 255);

        ADiamand.color = new Color32(255, 255, 255, 255);
        BDiamand.color = new Color32(255, 255, 255, 255);
        BDiamand.color = new Color32(255, 255, 255, 255);
        DDiamand.color = new Color32(255, 255, 255, 255);

        A.color = new Color32(255, 255, 255, 255);
        B.color = new Color32(255, 255, 255, 255);
        C.color = new Color32(255, 255, 255, 255);
        D.color = new Color32(255, 255, 255, 255);
    }

    public void Auflösen()
    {
        if (allesRichtig)
        {
            RichtigA.SetActive(true);
            RichtigC.SetActive(true);
            RichtigD.SetActive(true);
            RichtigB.SetActive(true);

            Richtig1.Play();//Partikel
            Richtig2.Play();
            AudioSource.clip = RichtigSound; //choose the right clip that should play now
            AudioSource.Play();//play the sound
            return;
        }

        //hol weiterknopf
        Animator.SetTrigger("WeiterKnopfHolen");

        if (AistRichtig)
        {
            RichtigA.SetActive(true);

            if (Bgewählt)
            {
                FalschB.SetActive(true);
            }
            else if (Cgewählt) 
            {
                FalschC.SetActive(true);
            }
            else if (Dgewählt)
            {
                FalschD.SetActive(true);
            }

            //abfrage ob richtig gewählt
            if (Agewählt == true)
            {
                RichtigGewählt = true;

                Richtig1.Play();//Partikel
                Richtig2.Play();
                AudioSource.clip = RichtigSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
            else
            {
                RichtigGewählt = false;

                Falsch1.Play();//Partikel
                Falsch2.Play();
                AudioSource.clip = FalschSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
        }
        else if (BistRichtig)
        {
            RichtigB.SetActive(true);
            
            if (Agewählt)
            {
                FalschA.SetActive(true);
            }
            else if (Cgewählt)
            {
                FalschC.SetActive(true);
            }
            else if (Dgewählt)
            {
                FalschD.SetActive(true);
            }

            //abfrage ob richtig gewählt
            if (Bgewählt == true)
            {
                RichtigGewählt = true;

                Richtig1.Play();//Partikel
                Richtig2.Play();
                AudioSource.clip = RichtigSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
            else
            {
                RichtigGewählt = false;

                Falsch1.Play();//Partikel
                Falsch2.Play();
                AudioSource.clip = FalschSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }

        }
        else if (CistRichtig)
        {
            RichtigC.SetActive(true);

            if (Agewählt)
            {
                FalschA.SetActive(true);
            }
            else if (Bgewählt)
            {
                FalschB.SetActive(true);
            }
            else if (Dgewählt)
            {
                FalschD.SetActive(true);
            }

            //abfrage ob richtig gewählt
            if (Cgewählt == true)
            {
                RichtigGewählt = true;

                Richtig1.Play();//Partikel
                Richtig2.Play();
                AudioSource.clip = RichtigSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
            else
            {
                RichtigGewählt = false;

                Falsch1.Play();//Partikel
                Falsch2.Play();
                AudioSource.clip = FalschSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
        }
        else if (DistRichtig)
        {
            RichtigD.SetActive(true);

            if (Agewählt)
            {
                FalschA.SetActive(true);
            }
            else if (Bgewählt)
            {
                FalschB.SetActive(true);
            }
            else if (Cgewählt)
            {
                FalschC.SetActive(true);
            }

            //abfrage ob richtig gewählt
            if (Dgewählt == true)
            {
                RichtigGewählt = true;

                Richtig1.Play();//Partikel
                Richtig2.Play();
                AudioSource.clip = RichtigSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
            else
            {
                RichtigGewählt = false;

                Falsch1.Play();//Partikel
                Falsch2.Play();
                AudioSource.clip = FalschSound; //choose the right clip that should play now
                AudioSource.Play();//play the sound
            }
        }
    }
    public void A_gewählt()
    {
        AuswahlA.SetActive(true);
        AuswahlB.SetActive(false);
        AuswahlC.SetActive(false);
        AuswahlD.SetActive(false);
        Agewählt = true;
        Bgewählt = false;
        Cgewählt = false;
        Dgewählt = false;

        AudioSource.clip = SelectSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
    public void B_gewählt()
    {
        AuswahlA.SetActive(false);
        AuswahlB.SetActive(true);
        AuswahlC.SetActive(false);
        AuswahlD.SetActive(false);
        Agewählt = false;
        Bgewählt = true;
        Cgewählt = false;
        Dgewählt = false;

        AudioSource.clip = SelectSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
    public void C_gewählt()
    {
        AuswahlA.SetActive(false);
        AuswahlB.SetActive(false);
        AuswahlC.SetActive(true);
        AuswahlD.SetActive(false);
        Agewählt = false;
        Bgewählt = false;
        Cgewählt = true;
        Dgewählt = false;

        AudioSource.clip = SelectSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
    public void D_gewählt()
    {
        AuswahlA.SetActive(false);
        AuswahlB.SetActive(false);
        AuswahlC.SetActive(false);
        AuswahlD.SetActive(true);
        Agewählt = false;
        Bgewählt = false;
        Cgewählt = false;
        Dgewählt = true;

        AudioSource.clip = SelectSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
}
