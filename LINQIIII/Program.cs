using System;
using System.Collections.Generic;
using System.Linq;

// Model for booking info
public class TourBooking
{
    public string? CustomerName { get; set; }
    public string? Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}


public class Program
{
    public static void Main()
    {
        // Sample list of bookings
        List<TourBooking> bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName="Aarav", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false },
            new TourBooking { CustomerName="Sita", Destination="Singapore", Price=45000, DurationInDay=5, IsInternational=true },
            new TourBooking { CustomerName="Bikash", Destination="Kathmandu", Price=12000, DurationInDay=4, IsInternational=false },
            new TourBooking { CustomerName="Rina", Destination="Dubai", Price=38000, DurationInDay=6, IsInternational=true },
            new TourBooking { CustomerName="Krish", Destination="Chitwan", Price=15000, DurationInDay=5, IsInternational=false }
        };

        // 1. FILTERING: price > 10000 AND duration > 4 days
        var filtered = bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4);

        // 2. TRANSFORMATION (Projection)
        // Create a new list with CustomerName, Destination, Category
        var projected = filtered
            .Select(b => new
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            });

        // 3. SORTING:
        // Domestic first → then International
        // If same category → sort by Price ascending
        var sorted = projected
            .OrderBy(x => x.Category == "International") // Domestic = false → comes first
            .ThenBy(x => x.Price);

        // 4. DISPLAY RESULTS
        Console.WriteLine(" Market Analysis Summary \n");

        foreach (var item in sorted)
        {
            Console.WriteLine(
                $"Customer: {item.CustomerName}\n" +
                $"Destination: {item.Destination}\n" +
                $"Category: {item.Category}\n" +
                $"Price: Rs. {item.Price}\n"
            );
        }
    }
}
