using System;
using System.Collections.Generic;
using System.Linq;

// MODELS

public class CashierSales
{
    public string CashierName { get; set; }
    public double SalesAmount { get; set; }
}

public class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

public class Song
{
    public string Title { get; set; }
    public int DurationInSeconds { get; set; }  // duration in seconds
}

public class Program
{
    public static void Main()
    {
        // 1. AGGREGATION OPERATORS

        List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales { CashierName = "Aashish", SalesAmount = 5000 },
            new CashierSales { CashierName = "Sita", SalesAmount = 6500 },
            new CashierSales { CashierName = "Rohan", SalesAmount = 4200 },
            new CashierSales { CashierName = "Mina", SalesAmount = 7800 }
        };

        int totalCashiers = salesList.Count();
        double totalSales = salesList.Sum(s => s.SalesAmount);
        double highestSale = salesList.Max(s => s.SalesAmount);
        double lowestSale = salesList.Min(s => s.SalesAmount);
        double avgSales = salesList.Average(s => s.SalesAmount);

        Console.WriteLine(" Supermarket Daily Sales Report ");
        Console.WriteLine($"Total Cashiers: {totalCashiers}");
        Console.WriteLine($"Total Sales: Rs. {totalSales}");
        Console.WriteLine($"Highest Sale: Rs. {highestSale}");
        Console.WriteLine($"Lowest Sale: Rs. {lowestSale}");
        Console.WriteLine($"Average Sale: Rs. {avgSales}");


        // 2. QUANTIFIER OPERATORS (Any / All)

        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Sujal", Age = 17 },
            new Applicant { Name = "Bikash", Age = 23 },
            new Applicant { Name = "Rina", Age = 19 },
            new Applicant { Name = "Sabu", Age = 16 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\n Election Applicant Age Check ");
        Console.WriteLine($"Any applicant under 18: {anyUnder18}");
        Console.WriteLine($"All applicants above 16: {allAbove16}");


        // 3. ELEMENT OPERATORS (First, Last, FirstOrDefault)

        List<Song> songs = new List<Song>
        {
            new Song { Title = "Bohemian Rhapsody", DurationInSeconds = 120 },
            new Song { Title = "Ode to the mets", DurationInSeconds = 250 },
            new Song { Title = "Nights", DurationInSeconds = 320 },
            new Song { Title = "Dirty Work", DurationInSeconds = 400 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();

        // First song above 4 minutes → 4 minutes = 240 seconds
        var firstAbove4Min = songs.First(s => s.DurationInSeconds > 240);

        // Safe search for song above 10 minutes → 600 seconds
        var safeAbove10Min = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

        Console.WriteLine("\n Music App Song Report ");
        Console.WriteLine($"First Song: {firstSong.Title}");
        Console.WriteLine($"Last Song: {lastSong.Title}");
        Console.WriteLine($"First Song Above 4 Min: {firstAbove4Min.Title}");
        Console.WriteLine($"First Song Above 10 Min (Safe): {(safeAbove10Min?.Title ?? "No song found")}");
    }
}
