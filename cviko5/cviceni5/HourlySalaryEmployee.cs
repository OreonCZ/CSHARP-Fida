public abstract class HourlySalaryEmployee : Employee
{
    public double HourlySalary {get; set;}
    public required int HoursWorked {get; set;}

        public HourlySalaryEmployee(string name, int age, double hourlySalary) 
        : base(name, age)
    {
        HourlySalary = hourlySalary;
    }

    public override double GetSalary()
    {
        return HourlySalary * HoursWorked + GetBonus();
    }

}