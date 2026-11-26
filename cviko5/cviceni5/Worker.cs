public class Worker : HourlySalaryEmployee
{
    public Worker(string name, int age) 
        : base(name, age, 130)
    {
        
    }

    public override double GetBonus()
    {
        //nastala by rekurze do nekonecna
        //if(HoursWorked >= 160) return 5_000 + GetBonus();
        if(HoursWorked >= 160) return 5_000 + base.GetBonus();
        return 0;
    }
}