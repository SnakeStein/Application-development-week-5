using System;

public class Rectangle
{
    // Private fields for length and breadth
    private double length;
    private double breadth;

    // Expression-bodied property for Length
    public double Length
    {
        get => length;
        set => length = value;
    }

    // Expression-bodied property for Breadth
    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    // Expression-bodied method to calculate area
    public double GetArea() => length * breadth;

    // Expression-bodied method to calculate perimeter
    public double GetPerimeter() => 2 * (length + breadth);

    // Expression-bodied method that returns rectangle details
    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
}

public class Program
{
    // Entry point of the program
    public static void Main(string[] args)
    {
        // Create rectangle object
        Rectangle r = new Rectangle();

        // Setting values
        r.Length = 10;
        r.Breadth = 5;

        // Output results
        Console.WriteLine(r.ShowDetails());
        Console.WriteLine($"Area: {r.GetArea()}");
        Console.WriteLine($"Perimeter: {r.GetPerimeter()}");
    }
}
