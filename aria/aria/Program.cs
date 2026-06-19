using System;

class Program
{
    static void Main()
    {
        string[] week = { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };

        Console.Write("Enter day number (1-7): ");
        if (byte.TryParse(Console.ReadLine(), out byte num) && num is >= 1 and <= 7)
            Console.WriteLine($"Day: {week[num - 1]}");
        else
            Console.WriteLine("Invalid input. Please enter a number between 1 and 7.");
    }
}