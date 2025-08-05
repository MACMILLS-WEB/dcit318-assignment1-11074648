using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Grade Calculator");
            Console.WriteLine("================");

            // Prompt user for numerical grade
            Console.Write("Enter a numerical grade (0-100): ");

            // Read and validate input
            double grade;
            if (double.TryParse(Console.ReadLine(), out grade))
            {
                // Validate grade range
                if (grade < 0 || grade > 100)
                {
                    Console.WriteLine("Error: Grade must be between 0 and 100.");
                }
                else
                {
                    // Determine letter grade
                    char letterGrade = GetLetterGrade(grade);
                    Console.WriteLine("Your letter grade is: " + letterGrade);
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter a valid numerical grade.");
            }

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

        // Method to determine letter grade based on numerical grade
        static char GetLetterGrade(double grade)
        {
            if (grade >= 90)
                return 'A';
            else if (grade >= 80)
                return 'B';
            else if (grade >= 70)
                return 'C';
            else if (grade >= 60)
                return 'D';
            else
                return 'F';
        }
    }
}