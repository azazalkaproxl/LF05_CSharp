using System;
using System.IO; // By Artem

try
{
    string[] data = new string[5]; // Creatign an empty array

    Console.Write("Vorname: ");
    data[0] = Console.ReadLine() ?? "";

    Console.Write("Name: ");
    data[1] = Console.ReadLine() ?? "";

    Console.Write("Postleitzahl: ");
    data[2] = Console.ReadLine() ?? "";

    Console.Write("Ort: ");
    data[3] = Console.ReadLine() ?? "";

    Console.Write("Straße: ");
    data[4] = Console.ReadLine() ?? "";

    Console.WriteLine("Gespeicherte Daten:");// output the data in this order: Vorname, Name, Postleitzahl, Ort und Straße
    Console.WriteLine($"Vorname: {data[0]}");
    Console.WriteLine($"Nachname: {data[1]}");
    Console.WriteLine($"Postleitzahl: {data[2]}"); // This whole thing is unnecessary tbh
    Console.WriteLine($"Ort: {data[3]}");
    Console.WriteLine($"Straße: {data[4]}");

    string zeile = string.Join(";", data) + ";"; // Connecting current data into a string

    Console.WriteLine(zeile); // another unnecessary output

    File.WriteAllText("Daten.txt", zeile);
    Console.WriteLine("\nDaten erfolgreich in 'Daten.txt' gespeichert.");

    string readText = File.ReadAllText("Daten.txt");  // Reading the txt

    Console.WriteLine("Eingelesener Inhalt aus der Datei:");
    Console.WriteLine(readText);                              // Reading output
}
catch (Exception e)
{
    Console.WriteLine("Ein Fehler ist aufgetreten: " + e.Message); // Error when there´s not enough storage or smth idk
}