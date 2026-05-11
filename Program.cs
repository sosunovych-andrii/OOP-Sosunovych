using System;

namespace OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter lab number");
            string input = Console.ReadLine();

            switch (input)
            {
                case "5":
                    Lab5.Run();
                    break;
                case "6":
                    Lab6.Run();
                    break;
                case "7":
                    Lab7.Run();
                    break;
                case "8":
                    Lab8.Run();
                    break;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }        
        }
    }
}