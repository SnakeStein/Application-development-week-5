class Program
{
    static void Main()
    {
        NepaliTeacher nt = new NepaliTeacher();
        EnglishTeacher et = new EnglishTeacher();

        nt.Teaching();
        nt.SalaryInfo();

        et.Teaching();
        et.SalaryInfo();
    }
}
