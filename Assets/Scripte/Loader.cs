using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro;
using System.Linq;

public class Loader : MonoBehaviour
{
    /*diese Klasse Läd Daten aus einer Json File, sie setzt dann folgendes fest :
    Logo Name
    Level Bezeichnungen
    Anzahl der Fragen
    Erzeugung der Fragen und platzierung in der szene dabei alle Texte anpassen und welche antwort richtig ist
    */


    public string[] lines;
    public TMP_Text logoText;

    void Start()
    {
        // Pfad zur Textdatei relativ zum Speicherort der .exe
        string filePath = Path.Combine(Application.dataPath, "../ANWEISUNGEN_UND_DATEN.txt");

        if (File.Exists(filePath))
        {
            // Den gesamten Text aus der Datei laden
            string fileContent = File.ReadAllText(filePath);

            // Den Text in Zeilen aufteilen
            lines = fileContent.Split('\n');
        }
        else
        {
            Debug.LogError("Die Textdatei wurde nicht gefunden: " + filePath);
        }

        //initiallisiere alles
        setzeLogoText();
        setzeLevelTexte();
    }

    private string loadLevelBezeichnung(int i)
    {
        string searchPattern = $"Level Bezeichnung {i} :";

        foreach (string line in lines)
        {
            if (line.StartsWith(searchPattern))
            {
                string bezeichnung = line.Substring(searchPattern.Length).TrimStart();
                return bezeichnung;
            }
        }
        Debug.LogError($"Keine Bezeichnung für Level {i} gefunden.");
        return null;
    }

    public (string frage, string antwortA, string antwortB, string antwortC, string antwortD, bool AistRichtig, bool BistRichtig, bool CistRichtig, bool DistRichtig) createQuestion(int i)
    {
        string searchPattern = $"Frage {i} :";

        // Finde die Zeile, die mit "Frage {i}:" beginnt
        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            if (lines[lineIndex].StartsWith(searchPattern))
            {
                // Extrahiere die Frage und Antworten
                string frage = lines[lineIndex + 1].Split(':')[1].Trim();
                string antwortA = lines[lineIndex + 2].Split(':')[1].Trim();
                string antwortB = lines[lineIndex + 3].Split(':')[1].Trim();
                string antwortC = lines[lineIndex + 4].Split(':')[1].Trim();
                string antwortD = lines[lineIndex + 5].Split(':')[1].Trim();

                // Extrahiere die richtigen Antworten
                string richtigeAntwort = lines[lineIndex + 6].Split(':')[1].Trim();
                string[] richtigeAntworten = richtigeAntwort.Split(',').Select(r => r.Trim()).ToArray();

                // Setze die richtigen Antworten
                bool AistRichtig = richtigeAntworten.Contains("A");
                bool BistRichtig = richtigeAntworten.Contains("B");
                bool CistRichtig = richtigeAntworten.Contains("C");
                bool DistRichtig = richtigeAntworten.Contains("D");

                // Rückgabe als Tuple
                return (frage, antwortA, antwortB, antwortC, antwortD, AistRichtig, BistRichtig, CistRichtig, DistRichtig);
            }
        }
        Debug.LogError($"Keine Frage {i} gefunden.");
        return (null, null, null, null, null, false, false, false, false);
    }


    private void setzeLevelTexte()
    {
        //hab ge hardcoded dass es genau 12 level geben muss
        for (int i = 0; i < 12 ; i++)
        {
            FindObjectOfType<Level_handler>().LevelTexts[i].text = loadLevelBezeichnung(i+1);
        }
    }

    private void setzeLogoText()
    {
        string searchPattern = "Titelname :";

        foreach (string line in lines)
        {
            if (line.StartsWith(searchPattern))
            {
                string titel = line.Substring(searchPattern.Length).TrimStart();
                logoText.text = titel;
                return;
            }
        }
        Debug.LogError("Keine Zeile mit Titelname gefunden."); // Fehlerprotokollierung, falls kein Titel gefunden wurde
    }


}
