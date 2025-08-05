using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Triangle Type Identifier");
            Console.WriteLine("========================");

            // Prompt user for three sides of triangle
            Console.WriteLine("Enter the three sides of the triangle:");

            Console.Write("Side 1: ");
            double side1;
            if (!double.TryParse(Console.ReadLine(), out side1) || side1 <= 0)
            {
                Console.WriteLine("Error: Please enter a valid positive number for side 1.");
                WaitForExit();
                return;
            }

            Console.Write("Side 2: ");
            double side2;
            if (!double.TryParse(Console.ReadLine(), out side2) || side2 <= 0)
            {
                Console.WriteLine("Error: Please enter a valid positive number for side 2.");
                WaitForExit();
                return;
            }

            Console.Write("Side 3: ");
            double side3;
            if (!double.TryParse(Console.ReadLine(), out side3) || side3 <= 0)
            {
                Console.WriteLine("Error: Please enter a valid positive number for side 3.");
                WaitForExit();
                return;
            }

            // Check if the sides can form a valid triangle
            if (!IsValidTriangle(side1, side2, side3))
            {
                Console.WriteLine("Error: The given sides cannot form a valid triangle.");
                Console.WriteLine("(The sum of any two sides must be greater than the third side)");
            }
            else
            {
                // Determine triangle type
                string triangleType = GetTriangleType(side1, side2, side3);
                Console.WriteLine("Triangle type: " + triangleType);
            }

            WaitForExit();
        }

        // Method to check if three sides can form a valid triangle
        static bool IsValidTriangle(double side1, double side2, double side3)
        {
            return (side1 + side2 > side3) &&
                   (side1 + side3 > side2) &&
                   (side2 + side3 > side1);
        }

        // Method to determine triangle type based on side lengths
        static string GetTriangleType(double side1, double side2, double side3)
        {
            // Check for equilateral triangle (all sides equal)
            if (Math.Abs(side1 - side2) < 0.0001 &&
                Math.Abs(side2 - side3) < 0.0001 &&
                Math.Abs(side1 - side3) < 0.0001)
            {
                return "Equilateral";
            }
            // Check for isosceles triangle (two sides equal)
            else if (Math.Abs(side1 - side2) < 0.0001 ||
                     Math.Abs(side2 - side3) < 0.0001 ||
                     Math.Abs(side1 - side3) < 0.0001)
            {
                return "Isosceles";
            }
            // Otherwise, it's a scalene triangle (no sides equal)
            else
            {
                return "Scalene";
            }
        }

        // Helper method to wait for user input before exiting
        static void WaitForExit()
        {
            Console.WriteLine("Press any key to exit...");
            try
            {
                Console.ReadKey();
            }
            catch (InvalidOperationException)
            {
                // Handle the case when console input is redirected
                Console.WriteLine("Program completed.");
            }
        }
    }
}