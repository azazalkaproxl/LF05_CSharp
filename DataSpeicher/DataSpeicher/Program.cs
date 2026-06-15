using System;
using System.IO; // Artem Hrysha | 27.03.2026

while (true)
{
  try
  {
    string path = "Daten.txt";

    Console.WriteLine("\nL = Lesen, S = Schreiben, Q = Beenden");  // nav menu
    string input = Console.ReadLine().ToUpper();

    if (input == "S")
    {
      while (true)
      {
        string[] sepData = new string[5];

        Console.WriteLine("Gib mir Vorname");
        sepData[0] = Console.ReadLine();

        Console.WriteLine("Gib mir Name");
        sepData[1] = Console.ReadLine();

        Console.WriteLine("Gib mir PLZ");
        sepData[2] = Console.ReadLine();

        Console.WriteLine("Gib mir Ort");
        sepData[3] = Console.ReadLine();

        Console.WriteLine("Gib mir Straße");
        sepData[4] = Console.ReadLine();

        string data = string.Join(";", sepData) + ";";

        File.AppendAllText(path, data + Environment.NewLine);

        Console.WriteLine("Gespeichert: " + data);

        Console.WriteLine("Noch eine Person? (j/n)");
        string answer = Console.ReadLine().ToLower();

        if (answer != "j")
        {
          break;
        }
      }
    }
    else if (input == "L")
    {
      if (File.Exists(path))
      {
        string[] lines = File.ReadAllLines(path);

        Console.WriteLine("\nInhalt der Datei:");
        foreach (string line in lines)
        {
          Console.WriteLine(line);
        }
      }
      else
      {
        Console.WriteLine("Datei existiert noch nicht.");
      }
    }
    else if (input == "Q")

    {
      break;
    }
    else
    {
      Console.WriteLine("Ungültige Eingabe!");
    }
  }
  catch (IOException ex)
  {
    Console.WriteLine($"Ein Fehler ist aufgetreten: {ex.Message}");
  }
  catch (Exception ex)
  {
    Console.WriteLine($"Unerwarteter Fehler: {ex.Message}");
  }
}
