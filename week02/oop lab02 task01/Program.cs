using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_lab02_task01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str;
            int age;
            double washingMachinePrice;
            int toyPrice;
            Console.WriteLine("Enter the age : ");

            str = Console.ReadLine();

            age = int.Parse(str);
            Console.Write(age);

            Console.WriteLine("Enter the price of Washing Machine : ");
            str = Console.ReadLine();

            washingMachinePrice = double.Parse(str);
            Console.Write(washingMachinePrice);

            Console.WriteLine("Enter the price of toy : ");
            str = Console.ReadLine();

            toyPrice = int.Parse(str);
            Console.Write(toyPrice);

            int toyCount = 0;
            double savedMoney = 0;
            double birthdayMoney = 0;
            for (int i = 1; i <= age; i++)
            {
                if (i % 2 == 0)
                {
                    birthdayMoney += 10;
                    savedMoney += birthdayMoney - 1;

                }
                else
                {
                    toyCount++;
                }
            }
            savedMoney += toyCount * toyPrice;


            if (savedMoney >= washingMachinePrice)
            {
                Console.WriteLine($"Yes! {savedMoney - washingMachinePrice}");
            }
            else
            {
                Console.WriteLine($"No! {washingMachinePrice - savedMoney}");
            }




        }
    }
}
