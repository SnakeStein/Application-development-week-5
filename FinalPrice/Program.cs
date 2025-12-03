using System;

// Delegate that accepts price and returns discounted price
public delegate double DiscountStrategy(double price);

public class Program
{
    // Existing Discount Methods
    public static double FestivalDiscount(double price) => price * 0.80;   // 20% off
    public static double SeasonalDiscount(double price) => price * 0.90;   // 10% off
    public static double NoDiscount(double price) => price;                // 0% off

    // 2.1 Method that applies any discount strategy
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        => strategy(originalPrice);   // apply passed delegate

    public static void Main()
    {
        double original = 1000;

        Console.WriteLine("Applying Predefined Discount Strategies");

        // 2.2 Passing discount strategies one by one
        Console.WriteLine($"Festival Discount Price: {CalculateFinalPrice(original, FestivalDiscount)}");
        Console.WriteLine($"Seasonal Discount Price: {CalculateFinalPrice(original, SeasonalDiscount)}");
        Console.WriteLine($"No Discount Price:      {CalculateFinalPrice(original, NoDiscount)}");

        Console.WriteLine("\n Applying Lambda Discount (30% OFF) ");

        // 2.3 Passing a lambda expression (30% discount)
        double finalWithLambda = CalculateFinalPrice(original, price => price * 0.70);
        Console.WriteLine($"Lambda 30% Discount Price: {finalWithLambda}");
    }
}
