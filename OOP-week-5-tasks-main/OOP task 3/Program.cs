class Program
{
    static void Main()
    {
        Printer p = new Printer();
        p.Print("Hello");
        p.Print(123);
        p.Print("Repeat", 3);
    }
}
