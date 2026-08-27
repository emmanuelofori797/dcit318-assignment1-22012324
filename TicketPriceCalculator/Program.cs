using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();

        int age;
        bool isValid = int.TryParse(input, out age);

        if (!isValid || age < 0)
        {
            Console.WriteLine("Invalid input. Please enter a valid age.");
            return;
        }

        const double regularPrice = 10.0;
        const double discountedPrice = 7.0;

        double ticketPrice;

        if (age >= 65 || age <= 12)
        {
            ticketPrice = discountedPrice;
        }
        else
        {
            ticketPrice = regularPrice;
        }

        Console.WriteLine($"Age: {age} -> Ticket Price: GHC{ticketPrice:F2}");
    }
}
