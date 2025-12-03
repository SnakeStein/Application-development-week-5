using System;

// Delegate that accepts two integers and returns an integer
public delegate int Calculate(int a, int b);

// Delegate that accepts price and returns discounted price
public delegate double DiscountStrategy(double price);

public class Program
{
    // Method for addition
    public static int Add(int a, int b) => a + b;

    // Method for subtraction
    public static int Subtract(int a, int b) => a - b;

    // Festival discount: 20% off
    public static double FestivalDiscount(double price) => price * 0.80;

    // Seasonal discount: 10% off
    public static double SeasonalDiscount(double price) => price * 0.90;

    // No discount: return price as it is
    public static double NoDiscount(double price) => price;

    public static void Main()
    {
        // Using the Calculate delegate
        Calculate calcAdd = Add;
        Calculate calcSub = Subtract;

        Console.WriteLine("Using Calculate Delegate:");
        Console.WriteLine($"10 + 5 = {calcAdd(10, 5)}");
        Console.WriteLine($"10 - 5 = {calcSub(10, 5)}");

        Console.WriteLine("\nUsing DiscountStrategy Delegate:");

        double price = 1000;

        DiscountStrategy festival = FestivalDiscount;
        DiscountStrategy seasonal = SeasonalDiscount;
        DiscountStrategy none = NoDiscount;

        Console.WriteLine($"Festival Discount on {price}: {festival(price)}");
        Console.WriteLine($"Seasonal Discount on {price}: {seasonal(price)}");
        Console.WriteLine($"No Discount on {price}: {none(price)}");
    }
}
