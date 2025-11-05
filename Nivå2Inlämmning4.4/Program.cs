using System;
using System.ComponentModel.Design;

namespace niv2upg4._4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välj ett av följande alternativ:");
            Console.WriteLine("1.Subtrahera ett tal med ett annat.");
            Console.WriteLine("2.Dividera ett tal med ett annat.");
            Console.WriteLine("3.Avsluta programmet.");
            int val;
            do
            {
                val = int.Parse(Console.ReadLine());

                if (val == 1)
                {
                    Console.WriteLine("Skriv in subtraktionen du vill göra. (utan punkt och mellanslag)");
                    string subtraktion = Console.ReadLine();
                    int minusindex = subtraktion.IndexOf("-");
                    string Tal1 = subtraktion[..minusindex];
                    string Tal2 = subtraktion[(minusindex + 1)..];
                    int num1 = int.Parse(Tal1);
                    int num2 = int.Parse(Tal2);
                    int Differens = num1 - num2;
                    Console.WriteLine($"Differensen är {Differens}");
                }
                else if (val == 2) 
                {
                    Console.WriteLine("Skriv in de talen du vill dividera. (utan punkt och mellanslag)");
                    string division = Console.ReadLine();
                    int kvotindex = division.IndexOf("/");
                    string Div1 = division[..kvotindex];
                    string Div2 = division[(kvotindex + 1)..];
                    int tal1 = int.Parse(Div1);
                    int tal2 = int.Parse(Div2);
                    int kvot = tal1 / tal2;
                    Console.WriteLine($"Kvoten av dina tal är {kvot}");
                }
                else if (val == 3)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Du valde inte ett giltigt alternativ.");
                }

                Console.WriteLine("Välj ett till alternativ, avsluta med 3.");

                }
            while (val != 3);
        }
    }
}