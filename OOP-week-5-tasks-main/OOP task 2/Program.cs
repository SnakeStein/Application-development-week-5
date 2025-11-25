class Program
{
    static void Main()
    {
        Car c = new Car { Brand = "Toyota", Speed = 120, Seats = 4 };
        Motorcycle m = new Motorcycle { Brand = "Yamaha", Speed = 140, HasABS = true };

        c.Start();
        c.DisplayInfo();
        c.Stop();

        m.Start();
        m.DisplayInfo();
        m.Stop();
    }
}
