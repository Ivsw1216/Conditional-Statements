using System;

public class Practice01_4
{
    static void Main()
    {
        Console.Write("Enter exam score: ");
        int score = Convert.ToInt32(Console.ReadLine());

        string result = (score >= 50) ? "Passed" : "Failed";

        Console.WriteLine(result);
    }
}
