using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Level_handler : MonoBehaviour
{
    public int level = 0;

    public TMP_Text[] LevelTexts = new TMP_Text[13];

    public TMP_Text SiegesNachricht;
    public TMP_Text SiegesBackgr;
    private void Start()
    {
        Redo();
    }
    private void Update()
    {
        SiegesNachricht.text = LevelTexts[level].text;
        SiegesBackgr.text = LevelTexts[level].text;
    }

    public void Redo()
    {
        for (int i= 0; i<= LevelTexts.Length-1; i++)
        {
            LevelTexts[i].fontSize = 50;

            if (i!=3 || i!=7 || i!=11)
            {
                LevelTexts[i].color = new Color32(255, 255, 255, 255);
            }

            if (i == 3 || i==7 || i==11)
            {
                LevelTexts[i].color = new Color32(255, 112, 0, 255);
            }
        }
    }

    public void LevelUp()
    {

        if (level < 13) 
        {
            level = level + 1;
        }
        Redo();
        LevelTexts[level].fontSize = 55;
        LevelTexts[level].color = new Color32(255, 221, 0, 255);
    }
    public void LevelDown()
    {
        if (level!=-1 && level !=0)
        {
            if (level > -1)
            {
                level = level - 1;
            }
            Redo();
            LevelTexts[level].fontSize = 55;
            LevelTexts[level].color = new Color32(255, 221, 0, 255);
        }

        
    }
}
