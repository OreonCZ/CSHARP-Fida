public class Secretary : MonthlySalaryEmployee
{
    public Secretary(string name, int age) 
        : base(name, age, 20_000)
    {
        
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Pozice: sekretarka");
    }
}