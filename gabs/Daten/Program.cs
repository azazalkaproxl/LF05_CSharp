using System.IO;
using System;
String[] SplitDaten(string daten)
{
    string SHORT_TERM_MEMORY = "";
    string[] einzelneDaten = new string[5];
    int DatenAnzahl = 0;
    char[] array = daten.ToCharArray();
    string VOID;
    for(int i = 0; i < array.Length; i++)
    {
        VOID = daten.Substring(i, 1);
        if (!VOID.Equals(";"))
        {
            SHORT_TERM_MEMORY += VOID;
            
        }
        else if (VOID.Equals(";"))
        {

            einzelneDaten[DatenAnzahl] = SHORT_TERM_MEMORY;                     
            SHORT_TERM_MEMORY = "";
            DatenAnzahl++;
        }
    }
    return einzelneDaten;
}
void ReadOutDaten(string[] Daten)
{
    string[] DatenTypen = { "Vorname", "Name", "Postleitzahl", "Ort", "Straße" };
    for(int i = 0; i < DatenTypen.Length; i++)
    {
        Console.WriteLine(DatenTypen[i]+": " + Daten[i]);
    }
}
void Einlesen()
{
    string path = "Daten.txt";
    string[] EinzelneDaten = new string[5];
    string inputs = "";
    while (true)
    {
        EinzelneDaten = personenbezogeneDaten();
        if (!EinzelneDaten[0].Equals("NEUSTART86"))
        {
            break;
        }
    }
    foreach (string Input in EinzelneDaten)
    {
        inputs += Input + ";";
    }
    File.WriteAllText(path, inputs);
    Console.WriteLine("Ihre Angegebenen Datein:\n" + File.ReadAllText(path));
}

String[] personenbezogeneDaten()
{
    Console.WriteLine("Bitte geben sie Ihre Daten in Folgender Reinfolge ein:\n 1.Vorname , 2.Name , 3.Postleitzahl , 4.Ort , 5.Straße");
    string inputs = "";
    string[] gelesen = new string[5];
    for (int i = 0; i < gelesen.Length; i++)
    {
        try
        {
            Console.Write((i+1) + ". ");
            gelesen[i] = Console.ReadLine();
        }
        catch (Exception e)
        {
            Console.Write("Ein Fehler ist passiert!\n Prozess wird neu gestartet ");
            Thread.Sleep(400);
            gelesen[0] = "NEUSTART86";
            Console.Write(".");
            Thread.Sleep(400);
            Console.Write(".");
            Thread.Sleep(400);
            Console.Write(".");
            return gelesen;
        }

    }
    return gelesen;
}

while (true)
{
    string[] EinzelneDaten = new string[5];
    string path = "Daten.txt";
    Console.WriteLine("Was Möchten Sie Tun?\nL = Daten lesen\nS = Daten schreiben\nD = Daten Löschen\nE = Programm beenden/Exit\n");
    string INPUT = Console.ReadLine().ToUpperInvariant();
    if (INPUT.Equals("L"))
    {
        if (File.Exists(path))
        {
            ReadOutDaten(SplitDaten(File.ReadAllText(path)));
        }
        else
        {
            Console.WriteLine("Es gibt keine Daten zum Lesen.");
        }

    }
    else if (INPUT.Equals("S"))
    {
        Einlesen();
    }
    else if (INPUT.Equals("D"))
    {
        File.Delete(path);
    }
    else if (INPUT.Equals("E"))
    {
        break;
    }
}
