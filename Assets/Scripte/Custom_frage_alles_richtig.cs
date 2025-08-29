using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;
using TMPro;

public class Custom_frage_alles_richtig : MonoBehaviour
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

    public TMP_Text Atext;
    public TMP_Text Btext;
    public TMP_Text Ctext;
    public TMP_Text Dtext;

    public TMP_Text ADiamand;
    public TMP_Text BDiamand;
    public TMP_Text CDiamand;
    public TMP_Text DDiamand;

    public Animator Animator;

    private Allgemeinhandler aH;
    private Joker jk;

    public ParticleSystem Richtig1;
    public ParticleSystem Richtig2;

    public AudioClip RichtigSound;
    public AudioClip SelectSound;
    public AudioSource AudioSource;
    public AudioClip Woosh;
    private void Start()
    {
        aH = GameObject.FindObjectOfType<Allgemeinhandler>();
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

        if (Input.GetKeyDown(KeyCode.Return))
        {
            Auflösen();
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
        AudioSource.clip = Woosh; //choose the right clip that should play now
        AudioSource.Play();//play the sound
        FindObjectOfType<Joker>().canCallJoker = false;
        Animator.SetBool("Hochkommen", false);
        aH.weiter(true);
        Invoke("Deaktivieren", 1.3f);

    }

    public void Deaktivieren()
    {
        this.gameObject.SetActive(false);
    }
    public void FünfzigerJoker()
    {
        jk = GameObject.FindObjectOfType<Joker>();//Shake den 50/50 knopf
        jk.AllesRichtigFuffi();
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

        NeutralA.SetActive(true);
        NeutralB.SetActive(true);
        NeutralC.SetActive(true);
        NeutralD.SetActive(true);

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
    }

    public void Auflösen()
    {
        RichtigA.SetActive(true);
        RichtigC.SetActive(true);
        RichtigD.SetActive(true);
        RichtigB.SetActive(true);

        Richtig1.Play();//Partikel
        Richtig2.Play();
        AudioSource.clip = RichtigSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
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
        NeutralA.SetActive(true);
        NeutralB.SetActive(true);
        NeutralC.SetActive(true);
        NeutralD.SetActive(true);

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
        NeutralA.SetActive(true);
        NeutralB.SetActive(true);
        NeutralC.SetActive(true);
        NeutralD.SetActive(true);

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
        NeutralA.SetActive(true);
        NeutralB.SetActive(true);
        NeutralC.SetActive(true);
        NeutralD.SetActive(true);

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
        NeutralA.SetActive(true);
        NeutralB.SetActive(true);
        NeutralC.SetActive(true);
        NeutralD.SetActive(true);

        AudioSource.clip = SelectSound; //choose the right clip that should play now
        AudioSource.Play();//play the sound
    }
}
