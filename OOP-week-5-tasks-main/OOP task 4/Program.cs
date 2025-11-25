class Program
{
    static void Main()
    {
        Vehicle car = new Car();
        Vehicle bike = new Bike();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
