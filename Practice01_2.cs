using System;

public class Practice01_2
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number >= 0)
        {
            Console.WriteLine("The number " + number + " is positive.");
        }
        else
        {
            Console.WriteLine("The number " + number + " is negative.");
        }
    }
}
