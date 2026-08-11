using System;

public class Practice01_5
{
    static void Main()
    {
        char choice;

        do
        {
            Console.WriteLine();
            Console.WriteLine("Choose an option: [A] Area  [P] Perimeter  [X] Exit");
            Console.Write("Your choice: ");
            choice = Convert.ToChar(Console.ReadLine().Trim().ToUpper());

            if (choice == 'A' || choice == 'P')
            {
                Console.Write("Enter the radius of the circle: ");
                double radius = Convert.ToDouble(Console.ReadLine());

                if (choice == 'A')
                {
                    double area = Math.PI * radius * radius;
                    Console.WriteLine("Area: " + area.ToString("F2"));
                }
                else
                {
                    double perimeter = 2 * Math.PI * radius;
                    Console.WriteLine("Perimeter: " + perimeter.ToString("F2"));
                }
            }
            else if (choice == 'X')
            {
                Console.WriteLine("Exiting the application. Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select A, P, or X.");
            }

        } while (choice != 'X');
    }
}
