using System;

namespace DCIT318_Assignment1
{
    class TriangleTypeIdentifier
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter length of side 1:");
            double side1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter length of side 2:");
            double side2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter length of side 3:");
            double side3 = Convert.ToDouble(Console.ReadLine());

            // Check for triangle validity
            if ((side1 + side2 > side3) && (side1 + side3 > side2) && (side2 + side3 > side1))
            {
                if (side1 == side2 && side2 == side3)
                {
                    Console.WriteLine("Equilateral triangle");
                }
                else if (side1 == side2 || side1 == side3 || side2 == side3)
                {
                    Console.WriteLine("Isosceles triangle");
                }
                else
                {
                    Console.WriteLine("Scalene triangle");
                }
            }
            else
            {
                Console.WriteLine("The entered sides do not form a valid triangle.");
            }
        }
    }
}
