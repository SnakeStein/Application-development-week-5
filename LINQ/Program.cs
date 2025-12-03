using System;
using System.Collections.Generic;
using System.Linq;

// Book Model
public class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

// Student Model
public class Student
{
    public string Name { get; set; }
}

public class Program
{
    public static void Main()
    {
        // 1. SELECTING / PROJECTION → Square Numbers
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var squaredNumbers = numbers.Select(n => n * n).ToList();

        Console.WriteLine("Squared Numbers:");
        foreach (var sq in squaredNumbers)
            Console.WriteLine(sq);


        // 2. FILTERING (Where) → Books priced above Rs. 1000
        List<Book> books = new List<Book>
        {
            new Book { Title = "C# Programming", Price = 800 },
            new Book { Title = "Advanced Programming", Price = 1500 },
            new Book { Title = "Database Systems", Price = 1200 },
            new Book { Title = "Basic HTML", Price = 500 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000).ToList();

        Console.WriteLine("\nPremium Books (Price > Rs. 1000):");
        foreach (var b in premiumBooks)
            Console.WriteLine($"{b.Title} - Rs. {b.Price}");


        // 3. SORTING (OrderBy) → Sorting Student Names Alphabetically
        List<Student> students = new List<Student>
        {
            new Student { Name = "Manish" },
            new Student { Name = "Aarav" },
            new Student { Name = "Sita" },
            new Student { Name = "Bikash" },
            new Student { Name = "Krishna" },
            new Student { Name = "Usha" },
            new Student { Name = "Dipesh" },
            new Student { Name = "Rita" },
            new Student { Name = "Hari" },
            new Student { Name = "Kamal" }
        };

        var sortedStudents = students.OrderBy(s => s.Name).ToList();

        Console.WriteLine("\nSorted Students (Alphabetical Order):");
        foreach (var s in sortedStudents)
            Console.WriteLine(s.Name);
    }
}
