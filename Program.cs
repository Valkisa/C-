using System;
namespace ChristmasGifts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numberOfAdults = 0;
            int numberOfKids = 0;
            int toyPrice = 5;
            int sweaterPrice = 15;
            int totalToyCost = 0;
            int totalSweaterCost = 0;

            string input;
            while ((input = Console.ReadLine()) != "Christmas")
            {
                int age = int.Parse(input);

                if (age <= 16)
                {
                    numberOfKids++;
                    totalToyCost += toyPrice;
                }
                else
                {
                    numberOfAdults++;
                    totalSweaterCost += sweaterPrice;
                }
            }

            Console.WriteLine("Number of adults: " + numberOfAdults);
            Console.WriteLine("Number of kids: " + numberOfKids);
            Console.WriteLine("Money for toys: " + totalToyCost);
            Console.WriteLine("Money for sweaters: " + totalSweaterCost);
        }
    }
}
