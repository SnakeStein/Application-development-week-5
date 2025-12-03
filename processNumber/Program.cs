using System;

public class Program
{
    // Method that receives an array and a condition delegate
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))   // Apply the condition
                Console.WriteLine(n);
        }
    }

    public static void Main()
    {
        int[] nums = { 2, 5, 12, 7, 18, 3, 22, 9 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);   // Condition for even numbers

        Console.WriteLine("\nNumbers Greater Than 10:");
        ProcessNumbers(nums, n => n > 10);       // Condition for > 10
    }
}
