using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_lab02_task02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Pizza Points Checker ===\n");


            Console.Write("Enter minimum number of orders needed for a free pizza: ");
            int minOrders = int.Parse(Console.ReadLine());

            Console.Write("Enter minimum price per order to count: ");
            int minPrice = int.Parse(Console.ReadLine());

            Console.WriteLine("\nChecking which customers qualify...\n");

            CheckPizzaPoints(minOrders, minPrice);

            Console.WriteLine("\nPress Enter to exit.");
            Console.ReadLine();
        }

        static void CheckPizzaPoints(int minOrders, int minPrice)
        {
            string fileName = "Customers.txt";


            if (!File.Exists(fileName))
            {
                Console.WriteLine("Error: Customers.txt file not found!");
                return;
            }

            string[] lines = File.ReadAllLines(fileName);
            bool someoneQualifies = false;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;


                int startBracket = line.IndexOf('[');
                if (startBracket == -1)
                    continue;

                string customerName = line.Substring(0, startBracket).Trim();


                int endBracket = line.IndexOf(']', startBracket);
                if (endBracket == -1)
                    continue;

                string ordersString = line.Substring(startBracket + 1, endBracket - startBracket - 1);
                string[] orderPrices = ordersString.Split(',');

                int qualifyingOrders = 0;
                foreach (string priceText in orderPrices)
                {
                    if (int.TryParse(priceText.Trim(), out int price) && price >= minPrice)
                    {
                        qualifyingOrders++;
                    }
                }


                if (qualifyingOrders >= minOrders)
                {
                    Console.WriteLine(customerName);
                    someoneQualifies = true;
                }
            }


            if (!someoneQualifies)
            {
                Console.WriteLine("No customers qualify for a free pizza.");
            }

        }
    }
}
