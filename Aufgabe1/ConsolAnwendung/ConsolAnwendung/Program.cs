using System;

namespace Artem_Calculator;

class Program
{
    static void Main()
    {


        try
        {

            while (true)
            {
                // Input 
                Console.WriteLine("M = Multiplikation");
                Console.WriteLine("D = Division");
                Console.WriteLine("A = Addition");
                Console.WriteLine("S = Subtraktion");
                Console.WriteLine("X = Exit");
                Console.Write("Auswahl: ");

                string Choice = Console.ReadLine().ToLower();

                if (Choice == "x") 
                    break;


                {
                    Console.Write("Eingabe 1: ");
                    double value1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Eingabe 2: ");
                    double value2 = Convert.ToDouble(Console.ReadLine());

                    double result = 0;

                    switch (Choice)
                    {
                        case "m":
                            result = Multiplikation(value1, value2);
                            break;

                        case "d":
                            result = Division(value1, value2);
                            break;

                        case "a":
                            result = Addition(value1, value2);
                            break;

                        case "s":
                            result = Subtraktion(value1, value2);
                            break;

                        default:
                            Console.WriteLine("Ungültige Auswahl.");
                            continue;
                    }

                    Console.WriteLine("Ergebnis: " + result);
                }
            }
        }


        catch(Exception ex) { 
        
        {
            Console.WriteLine(value: "Fehler: " + ex.Message);
        }

        Console.WriteLine();
        }

        Console.WriteLine("Programm beendet.");
    }


    // Calculation methods
    static double Multiplikation(double a, double b)
    {
        {
            return a * b;
        }
    }
        static double Division(double a, double b)
        {
            try
            {
                if (b == 0)
                    throw new DivideByZeroException("Division durch 0 nicht erlaubt."); // Big Brain >:)

                return a / b;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fehler bei Division: " + ex.Message);
                return 0;
            }
        }

        static double Addition(double a, double b)
        {
            try
            {
                return a + b;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fehler bei Addition: " + ex.Message);
                return 0;
            }
        }

        static double Subtraktion(double a, double b)
        {
            try
            {
                return a - b;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fehler bei Subtraktion: " + ex.Message);
                return 0;
            }
        }
    }
    
