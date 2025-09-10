// See https://aka.ms/new-console-template for more information
using System;

namespace Workshop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv ett tal: ");
            string input = Console.ReadLine();

            int num;
            bool result;

            if (int.TryParse(input, out num))

                result = isEven(int num);

           
        }

        static bool isEven(int num)
        {
            int result = num % 2;
                if(result == 0)
        }

    }

}
