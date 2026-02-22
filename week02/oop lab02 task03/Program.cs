using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace oop_lab02_task03
{
    internal class Program
    {
        static int menu()
        {
            Console.WriteLine("1. SIGN IN");
            Console.WriteLine("2. SIGN UP");
            Console.WriteLine("3. EXIT");
            Console.Write("Enter Option: ");
            return int.Parse(Console.ReadLine());
        }

        static string parseData(string record, int field)
        {
            int comma = 1;
            string item = "";

            for (int x = 0; x < record.Length; x++)
            {
                if (record[x] == ',')
                {
                    comma++;
                }
                else if (comma == field)
                {
                    item += record[x];
                }
            }
            return item;
        }

        static void readData(string path, string[] name, string[] password)
        {
            int x = 0;

            if (File.Exists(path))
            {
                StreamReader fileVariable = new StreamReader(path);
                string record;

                while ((record = fileVariable.ReadLine()) != null && x < 5)
                {
                    name[x] = parseData(record, 1);
                    password[x] = parseData(record, 2);
                    x++;
                }

                fileVariable.Close();
            }
            else
            {
                Console.WriteLine("File does not exist.");
            }
        }

        static void signIn(string n, string p, string[] name, string[] password)
        {
            bool flag = false;

            for (int x = 0; x < 5; x++)
            {
                if (n == name[x] && p == password[x])
                {
                    Console.WriteLine("Valid User");
                    flag = true;
                    break;
                }
            }

            if (!flag)
            {
                Console.WriteLine("Invalid User");
            }

            Console.ReadKey();
        }

        static void signUp(string path, string n, string p)
        {
            StreamWriter file = new StreamWriter(path, true);
            file.WriteLine(n + "," + p);
            file.Close();
        }

        static void Main(string[] args)
        {
            string path = "C:\\Users\\meera\\Downloads\\2 semester\\oop lab\\oop week02\\oop lab02 task03\\users.txt";
            string[] names = new string[5];
            string[] password = new string[5];
            int option;

            do
            {
                readData(path, names, password);
                Console.Clear();

                option = menu();
                Console.Clear();

                if (option == 1)
                {
                    Console.Write("Enter Name: ");
                    string n = Console.ReadLine();

                    Console.Write("Enter Password: ");
                    string p = Console.ReadLine();

                    signIn(n, p, names, password);
                }
                else if (option == 2)
                {
                    Console.Write("Enter New Name: ");
                    string n = Console.ReadLine();

                    Console.Write("Enter New Password: ");
                    string p = Console.ReadLine();

                    signUp(path, n, p);
                }

            } while (option != 3);

        }
    }
}
