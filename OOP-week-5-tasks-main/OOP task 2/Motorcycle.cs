public class Motorcycle : Vehicle
{
    public bool HasABS { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("ABS: " + HasABS);
    }
}
