using System;using System.IO;void Main(){  while (true)  {    try    {      string path = @"Adressen.csv";      if (!File.Exists(path))      {        Console.WriteLine("Datei existiert nicht");        return; // oder: continue; für nächste Schleife      }      // Datei existiert => alle Zeilen einlesen      string[] zeilen = File.ReadAllLines(path);      if (zeilen.Length == 0)      {        Console.WriteLine("Datei ist leer");        return;      }      // Kopfzeile auswerten      string[] kopf = zeilen[0].Split(';');      Console.WriteLine("Spalten:");      for (int i = 0; i < kopf.Length; i++)      {        Console.WriteLine(i + " = " + kopf[i]);      }
      Console.WriteLine("Filter: PLZ 10000–11000 oder Beruf = Softwareentwickler/in");      // Ausgabe-Dateien vorbereiten      string outPlz = "Ausgabe-PLZ.csv";      string outBeruf = "Ausgabe-Beruf.csv";      using (StreamWriter swPlz = File.CreateText(outPlz))      using (StreamWriter swBeruf = File.CreateText(outBeruf))      {        // alle Datenzeilen (ohne Kopf) durchgehen        for (int i = 1; i < zeilen.Length; i++)        {          string[] spalten = zeilen[i].Split(';');          if (spalten.Length != kopf.Length)          {            // fehlerhafte Zeile überspringen            continue;          }          bool schreibtInPlz = false;          bool schreibtInBeruf = false;          // PLZ prüfen (Spalte 5, Index 5)          if (spalten.Length > 5 && int.TryParse(spalten[5], out int plz))          {            if (plz >= 10000 && plz <= 11000)            {              schreibtInPlz = true;            }          }          // Beruf prüfen (Spalte 8, Index 8)          if (spalten.Length > 8 && spalten[8] == "Softwareentwickler/in")          {            schreibtInBeruf = true;          }          if (schreibtInPlz)          {            swPlz.WriteLine(zeilen[i]);          }          if (schreibtInBeruf)          {            swBeruf.WriteLine(zeilen[i]);                   }        }      }      Console.WriteLine("Fertig! Gefilterte Datensätze wurden in die Ausgabedateien geschrieben.");      return; // nach einem Durchlauf beenden (while-Schleife verlassen)    }    catch (IOException ex)    {      Console.WriteLine($"Ein Fehler ist aufgetreten: {ex.Message}");    }    catch (Exception ex)    {      Console.WriteLine($"Unerwarteter Fehler: {ex.Message}");    }  }}


/*
 ALGORITHMUS FiltereAdressen

    WENN Datei "Adressen.csv" nicht existiert DANN
        GIB AUS "Datei existiert nicht"
        ENDE ALGORITHMUS
    ENDE WENN

    LESE alle Zeilen aus "Adressen.csv" in zeilen
    SETZE kopf ← erste Zeile von zeilen, geteilt an ";"
    GIB alle Spaltennamen von kopf mit Index aus

    ÖFFNE "Ausgabe-PLZ.csv" und "Ausgabe-Beruf.csv" zum Schreiben

    FÜR jede datenZeile in zeilen ab der 2. Zeile WIEDERHOLE
        TEILE datenZeile an ";" in spalten
        WENN spaltenanzahl ungleich kopfanzahl DANN
            FAHRE MIT NÄCHSTER datenZeile FORT
        ENDE WENN

        WENN spalten[5] eine Zahl zwischen 10000 und 11000 ist DANN
            SCHREIBE datenZeile nach "Ausgabe-PLZ.csv"
        ENDE WENN

        WENN spalten[8] = "Softwareentwickler/in" DANN
            SCHREIBE datenZeile nach "Ausgabe-Beruf.csv"
        ENDE WENN
    ENDE FÜR

    SCHLIESSE beide Ausgabedateien
    GIB AUS "Fertig"

ENDE ALGORITHMUS

*/
