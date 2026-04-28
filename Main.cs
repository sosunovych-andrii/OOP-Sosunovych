using System;

namespace OOP
{
    class Labs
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
                default:
                    Console.WriteLine("Invalid number");
                    break;
            }        
        }
    }
}