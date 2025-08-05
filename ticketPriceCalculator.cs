using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Movie Theater Ticket Price Calculator");
            Console.WriteLine("====================================");

            // Standard and discounted prices
            const decimal STANDARD_PRICE = 10.00m;
            const decimal DISCOUNTED_PRICE = 7.00m;

            // Prompt user for age
            Console.Write("Enter your age: ");

            // Read and validate input
            int age;
            if (int.TryParse(Console.ReadLine(), out age))
            {
                // Validate age (reasonable range)
                if (age < 0 || age > 120)
                {
                    Console.WriteLine("Error: Please enter a valid age.");
                }
                else
                {
                    // Calculate ticket price based on age
                    decimal ticketPrice = CalculateTicketPrice(age, STANDARD_PRICE, DISCOUNTED_PRICE);

                    // Display result
                    Console.WriteLine("Your ticket price is: GHC" + ticketPrice.ToString("F2"));

                    // Display discount reason if applicable
                    if (ticketPrice == DISCOUNTED_PRICE)
                    {
                        if (age <= 12)
                            Console.WriteLine("(Child discount applied)");
                        else if (age >= 65)
                            Console.WriteLine("(Senior citizen discount applied)");
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter a valid age.");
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

        // Method to calculate ticket price based on age
        static decimal CalculateTicketPrice(int age, decimal standardPrice, decimal discountedPrice)
        {
            // Children (12 and below) and seniors (65 and above) get discounted price
            if (age <= 12 || age >= 65)
                return discountedPrice;
            else
                return standardPrice;
        }
    }
}