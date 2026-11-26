public class Manager : MonthlySalaryEmployee
{
    public Manager(string name, int age) 
        : base(name, age, 80_000)
    {
        
    }

    public override double GetSalary()
    {
        return MonthlySalary + Age * 500 + GetBonus();
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Pozice: manager");
    }
}